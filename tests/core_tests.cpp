#include "WinRarConfig.hpp"
#include "WinRarKeygen.hpp"
#include <algorithm>
#include <iostream>
#include <iterator>
#include <stdexcept>

static void Require(bool Value, const char* Message) {
    if (!Value) throw std::runtime_error(Message);
}

static void TestSampling() {
    const BigInteger Order = WinRarConfig::Order;
    const std::vector<BigInteger> Candidates = {0, Order, Order + 1, Order - 1};
    size_t Calls = 0;
    auto Fill = [&](void* Buffer, size_t Size) {
        Require(Calls < Candidates.size(), "sampler failed to accept a valid candidate");
        Candidates[Calls++].DumpAbs(Buffer, Size, true);
    };
    Require(winrar_keygen_detail::SampleNonzeroScalar(Order, Fill) == Order - 1,
            "sampler must reject zero and out-of-range candidates");
    Require(Calls == 4, "sampler did not consume the expected candidates");

    Require(winrar_keygen_detail::SampleNonzeroScalar(Order,
        [](void* Buffer, size_t Size) {
            std::memset(Buffer, 0, Size);
            static_cast<uint8_t*>(Buffer)[0] = 1;
        }) == BigInteger(1), "one must be accepted");

    Require(winrar_keygen_detail::SampleNonzeroScalar(BigInteger(17),
        [](void* Buffer, size_t Size) {
            Require(Size == 1, "unexpected sample size");
            static_cast<uint8_t*>(Buffer)[0] = 0xf0;
        }) == BigInteger(16), "excess high bits must be masked");
    Require(winrar_keygen_detail::SampleNonzeroScalar(BigInteger(256),
        [](void* Buffer, size_t Size) {
            Require(Size == 2, "byte-boundary sample size");
            static_cast<uint8_t*>(Buffer)[0] = 255;
            static_cast<uint8_t*>(Buffer)[1] = 0;
        }) == BigInteger(255), "byte-boundary group order");
    for (int InvalidOrder : {0, 1, -1}) {
        bool Threw = false;
        try {
            winrar_keygen_detail::SampleNonzeroScalar(BigInteger(InvalidOrder),
                [](void*, size_t) { throw std::runtime_error("must not read random source"); });
        } catch (const std::invalid_argument&) { Threw = true; }
        Require(Threw, "invalid order must be rejected before reading random bytes");
    }
    bool Threw = false;
    try {
        winrar_keygen_detail::SampleNonzeroScalar(Order,
            [](void*, size_t) { throw std::runtime_error("random source failed"); });
    } catch (const std::runtime_error& Error) {
        Threw = std::string(Error.what()) == "random source failed";
    }
    Require(Threw, "random source failures must propagate");
}

// Verify using the public key and the signature equation, rather than
// reproducing signing with the private key. This hash layout is the file format.
static bool Verify(const std::string& Item, const std::string& Message) {
    if (Item.size() != 122 || Item.substr(0, 2) != "60") return false;
    BigInteger S("0x" + Item.substr(2, 60));
    BigInteger R("0x" + Item.substr(62, 60));
    if (S.IsZero() || R.IsZero() || S >= WinRarConfig::Order || R >= WinRarConfig::Order)
        return false;
    Hasher Hash(HasherSha1Traits{}, Message.data(), Message.size());
    const auto Digest = Hash.Evaluate();
    uint8_t Bytes[30] = {};
    for (size_t i = 0; i < 20; ++i) Bytes[i] = Digest.Bytes[(i / 4) * 4 + 3 - i % 4];
    const uint8_t Tail[] = {0x43, 0x8d, 0xfd, 0x0f, 0x7c, 0x3c, 0xe3, 0xb4, 0xd1, 0x1b};
    std::copy(std::begin(Tail), std::end(Tail), Bytes + 20);
    BigInteger E(false, Bytes, sizeof(Bytes), true);
    auto Point = WinRarConfig::G * S + WinRarConfig::PublicKey * R;
    if (Point.IsAtInfinity()) return false;
    BigInteger X(false, Point.GetX().Dump(), true);
    return (X + E) % WinRarConfig::Order == R;
}

static void TestSignatures() {
    using Keygen = WinRarKeygen<WinRarConfig>;
    Require(WinRarConfig::G * WinRarConfig::PrivateKey == WinRarConfig::PublicKey,
            "configured public key does not match private key");
    Require((WinRarConfig::G * WinRarConfig::Order).IsAtInfinity(),
            "configured order is not the generator order");
    for (const char* User : {"Github", "utf8:测试用户"}) {
        const auto Info = Keygen::GenerateRegisterInfo(User, "Single PC usage license");
        Require(Verify(Info.Items[1], Info.LicenseType), "license signature is invalid");
        Require(Verify(Info.Items[2], Info.UserName + Info.Items[0]), "username signature is invalid");
        Require(!Verify(Info.Items[1], Info.LicenseType + "tampered"), "modified license must fail verification");
        Require(!Verify(Info.Items[2], Info.UserName + "tampered" + Info.Items[0]), "modified user must fail verification");
    }
    Require(Keygen::HelperStringFormat("%010u", 0u) == "0000000000", "zero checksum padding");
    Require(Keygen::HelperStringFormat("%010u", 0xffffffffu) == "4294967295", "maximum checksum formatting");
}

int main() {
    try {
        TestSampling();
        TestSignatures();
        std::cout << "Core tests passed\n";
        return 0;
    } catch (const std::exception& Error) {
        std::cerr << Error.what() << '\n';
        return 1;
    }
}

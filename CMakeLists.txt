cmake_minimum_required(VERSION 3.16)
project(winrar-keygen LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
if(MSVC)
    set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")
    add_compile_options(/utf-8)
endif()

# Version
set(APP_VERSION "4.3.0")

add_executable(winrar-keygen
    _tmain.cpp
    BigInteger.hpp
    EllipticCurveGF2m.hpp
    GaloisField.hpp
    Hasher.hpp
    HasherCrc32Traits.hpp
    HasherSha1Traits.hpp
    WinRarConfig.hpp
    WinRarKeygen.hpp
)

if(WIN32)
    enable_language(RC)
    target_sources(winrar-keygen PRIVATE winrar-keygen.rc)
endif()

target_compile_definitions(winrar-keygen PRIVATE
    APP_VERSION="${APP_VERSION}"
)

# Share the same GMP/MPIR installation between the application and tests.
add_library(keygen-dependencies INTERFACE)
find_path(GMP_INCLUDE_DIR gmp.h REQUIRED)
target_include_directories(keygen-dependencies INTERFACE ${GMP_INCLUDE_DIR} ${CMAKE_CURRENT_SOURCE_DIR})

# macOS Universal Binary support
if(APPLE AND CMAKE_OSX_ARCHITECTURES)
    message(STATUS "Building macOS Universal Binary: ${CMAKE_OSX_ARCHITECTURES}")
endif()

# Static linking on Linux for portable binaries
if(CMAKE_SYSTEM_NAME STREQUAL "Linux")
    find_library(GMP_STATIC_LIBRARY libgmp.a)
    if(GMP_STATIC_LIBRARY)
        target_link_libraries(keygen-dependencies INTERFACE ${GMP_STATIC_LIBRARY})
        target_link_options(keygen-dependencies INTERFACE -static-libgcc -static-libstdc++)
        message(STATUS "Using static GMP: ${GMP_STATIC_LIBRARY}")
    else()
        find_library(GMP_LIBRARY gmp REQUIRED)
        target_link_libraries(keygen-dependencies INTERFACE ${GMP_LIBRARY})
        message(STATUS "Using dynamic GMP: ${GMP_LIBRARY}")
    endif()
else()
    find_library(GMP_LIBRARY NAMES gmp mpir REQUIRED)
    target_link_libraries(keygen-dependencies INTERFACE ${GMP_LIBRARY})
endif()

if(WIN32)
    target_link_libraries(keygen-dependencies INTERFACE bcrypt advapi32 ntdll)
    target_link_libraries(winrar-keygen PRIVATE winhttp)
endif()
target_link_libraries(winrar-keygen PRIVATE keygen-dependencies)

include(CTest)
if(BUILD_TESTING)
    add_executable(keygen-core-tests tests/core_tests.cpp)
    target_link_libraries(keygen-core-tests PRIVATE keygen-dependencies)
    add_test(NAME core COMMAND keygen-core-tests)
    set_tests_properties(core PROPERTIES TIMEOUT 30)
    if(NOT CMAKE_CROSSCOMPILING)
        find_package(Python3 COMPONENTS Interpreter REQUIRED)
        add_test(NAME cli COMMAND ${Python3_EXECUTABLE}
            ${CMAKE_CURRENT_SOURCE_DIR}/tests/test_cli.py
            --binary $<TARGET_FILE:winrar-keygen>)
        set_tests_properties(cli PROPERTIES TIMEOUT 60)
    endif()
endif()

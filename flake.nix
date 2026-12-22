{
  inputs = {
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";

    # The git submodules the build needs, which github: sources leave out. Keep the commits the same as git's.
    ilspy = { url = "github:dnSpyEx/ILSpy/b063cd99fbfc052a022634a1efb5dd2ddddb7fbb"; flake = false; };
    nrefactory = { url = "github:dnSpyEx/nrefactory/a346fd1967cfffbc7283a5bad216c8fd3bff78ce"; flake = false; };
    mono-debugger = { url = "github:dnSpyEx/Mono.Debugger.Soft/d12451c209b605b7192458192946966fff7217cb"; flake = false; };
    expression-compiler = { url = "github:dnSpyEx/Roslyn.ExpressionCompiler/813c252e70b046947db7a6fcc2313ecdddb54342"; flake = false; };
    images = { url = "github:dnSpyEx/dnSpy.Images/7020cd2e45fff7caa73ce20b313c31e6c011650b"; flake = false; };
  };

  outputs = inputs:
    let
      pkgs = inputs.nixpkgs.legacyPackages.x86_64-linux;
    in {
      packages.x86_64-linux.default = pkgs.buildDotnetModule {
        pname = "dnspy";
        version = "6.6.0";
        src = inputs.self;

        postPatch = ''
          cp -rT --no-preserve=mode ${inputs.ilspy} Extensions/ILSpy.Decompiler/ICSharpCode.Decompiler
          cp -rT --no-preserve=mode ${inputs.nrefactory} Extensions/ILSpy.Decompiler/NRefactory
          cp -rT --no-preserve=mode ${inputs.mono-debugger} Extensions/dnSpy.Debugger/Mono.Debugger.Soft
          cp -rT --no-preserve=mode ${inputs.expression-compiler} dnSpy/Roslyn/Roslyn.ExpressionCompiler
          cp -rT --no-preserve=mode ${inputs.images} dnSpy/dnSpy.Images
        '';

        dotnet-sdk = pkgs.dotnetCorePackages.sdk_10_0;
        nugetDeps = ./nuget-deps.json;

        # The app and its extensions, which it loads from its own directory
        projectFile = [
          "dnSpy/dnSpy/dnSpy.csproj"
          "Extensions/dnSpy.Analyzer/dnSpy.Analyzer.csproj"
          "Extensions/dnSpy.AsmEditor/dnSpy.AsmEditor.csproj"
          "Extensions/dnSpy.BamlDecompiler/dnSpy.BamlDecompiler.csproj"
          "Extensions/dnSpy.Debugger/dnSpy.Debugger/dnSpy.Debugger.csproj"
          "Extensions/dnSpy.Debugger/dnSpy.Debugger.DotNet/dnSpy.Debugger.DotNet.csproj"
          "Extensions/dnSpy.Debugger/dnSpy.Debugger.DotNet.CorDebug/dnSpy.Debugger.DotNet.CorDebug.csproj"
          "Extensions/dnSpy.Debugger/dnSpy.Debugger.DotNet.Mono/dnSpy.Debugger.DotNet.Mono.csproj"
          "Extensions/dnSpy.Scripting.Roslyn/dnSpy.Scripting.Roslyn.csproj"
          "Extensions/dnSpy.StringSearcher/dnSpy.StringSearcher.csproj"
          "Extensions/ILSpy.Decompiler/dnSpy.Decompiler.ILSpy/dnSpy.Decompiler.ILSpy.csproj"
        ];
        dotnetFlags = [ "-p:EnableWindowsTargeting=false" ]; # Needs no Windows reference assemblies
        dotnetInstallFlags = [ "--framework=net10.0" ]; # The projects set TargetFrameworks; publishing needs one
        executables = [ "dnSpy" ];
        useDotnetFromEnv = true; # Prefer the user's .NET, also for the programs dnSpy debugs
        runtimeDeps = [ pkgs.libGL pkgs.openssl ]; # For Avalonia and the user's .NET; nixpkgs adds the X11 libraries

        meta = {
          description = ".NET debugger and assembly editor";
          license = pkgs.lib.licenses.gpl3Plus;
          platforms = [ "x86_64-linux" ];
          mainProgram = "dnSpy";
        };
      };
    };
}

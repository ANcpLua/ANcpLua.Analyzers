; Unshipped analyzer release
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### Changed Rules

Rule ID | New Category | New Severity | Old Category | Old Severity | Notes
--------|--------------|--------------|--------------|--------------|-------
AL1005 | Design | Disabled | Design | Warning | Al1005FieldNameConflictWithPrimaryConstructorAnalyzer
AL1009 | Threading | Disabled | Threading | Warning | Al1009LockKeywordAnalyzer
AL1010 | Style | Disabled | Style | Warning | Al1010PreferPatternMatchingAnalyzer
AL1011 | Style | Disabled | Style | Info | Al1011NormalizeNullGuardStyleAnalyzer
AL1012 | Style | Disabled | Style | Info | Al1012CombineDeclarationWithNullCheckAnalyzer
AL1105 | ASP.NET Core | Disabled | ASP.NET Core | Warning | Al1105MissingResilienceConfigurationAnalyzer
AL1106 | ASP.NET Core | Disabled | ASP.NET Core | Warning | Al1106MissingHealthChecksAnalyzer
AL1107 | Configuration | Disabled | Configuration | Info | Al1107ConsiderConnectionStringAnalyzer
AL1108 | ASP.NET Core | Disabled | ASP.NET Core | Warning | Al1108MissingServiceDiscoveryAnalyzer
AL1200 | Roslyn Utilities | Disabled | Roslyn Utilities | Info | Al1200UseIsEqualToAnalyzer
AL1201 | Roslyn Utilities | Disabled | Roslyn Utilities | Info | Al1201UseHasAttributeAnalyzer
AL1202 | Roslyn Utilities | Disabled | Roslyn Utilities | Info | Al1202UseTypeHierarchyAnalyzer
AL1203 | Roslyn Utilities | Disabled | Roslyn Utilities | Info | Al1203UseOperationExtensionsAnalyzer
AL1204 | Roslyn Utilities | Disabled | Roslyn Utilities | Info | Al1204UseOrEmptyAnalyzer
AL1205 | Roslyn Utilities | Disabled | Roslyn Utilities | Info | Al1205UseToImmutableArrayOrEmptyAnalyzer
AL1206 | Roslyn Utilities | Disabled | Roslyn Utilities | Info | Al1206UseWhereNotNullAnalyzer
AL1207 | Roslyn Utilities | Disabled | Roslyn Utilities | Info | Al1207UseToDisplayStringExtensionsAnalyzer
AL1208 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1208UseGuardNotNullAnalyzer
AL1209 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1209UseTryParseExtensionsAnalyzer
AL1210 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1210UseStringComparisonExtensionsAnalyzer
AL1211 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1211UseAttributeExtensionsAnalyzer
AL1212 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1212UseGuardNotNullOrEmptyAnalyzer
AL1213 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1213UseGuardNotNullOrWhiteSpaceAnalyzer
AL1214 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1214UseGuardNotZeroAnalyzer
AL1215 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1215UseGuardNotNegativeAnalyzer
AL1216 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1216UseGuardPositiveAnalyzer
AL1217 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1217UseGuardNotEmptyGuidAnalyzer
AL1218 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1218UseGuardDefinedEnumAnalyzer
AL1219 | Roslyn Utilities | Disabled | Roslyn Utilities | Info | Al1219UseStringComparisonAnyExtensionsAnalyzer
AL1220 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1220UseGuardForThrowIfAnalyzer
AL1307 | Reliability | Disabled | Reliability | Warning | Al1307FireAndForgetTaskAnalyzer
AL1308 | Reliability | Disabled | Reliability | Warning | Al1308PreferTryParseAnalyzer
AL1309 | Reliability | Disabled | Reliability | Warning | Al1309EmptyCatchBlockAnalyzer
AL1311 | Usage | Disabled | Usage | Info | Al1311UnnecessaryLinqMaterializationAnalyzer
AL1312 | Reliability | Disabled | Reliability | Warning | Al1312ReadModifyWriteWithoutTransactionAnalyzer
AL1313 | Reliability | Disabled | Reliability | Info | Al1313CancellationTokenPropagationAnalyzer
AL1314 | Reliability | Disabled | Reliability | Warning | Al1314UseExplicitMidpointRoundingAnalyzer
AL1405 | AOT Testing | Disabled | AOT Testing | Warning | Al1405UnnecessaryAotUnsafeAnalyzer
AL1407 | AOT Testing | Disabled | AOT Testing | Warning | Al1407AvoidExpressionCompileAnalyzer
AL1408 | AOT Testing | Disabled | AOT Testing | Warning | Al1408AvoidActivatorCreateInstanceAnalyzer
AL1409 | AOT Testing | Disabled | AOT Testing | Warning | Al1409AvoidTypeGetTypeAnalyzer
AL1501 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1501SymbolStoredInModelAnalyzer
AL1502 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1502UseIncrementalGeneratorAnalyzer
AL1503 | Roslyn Utilities | Disabled | Roslyn Utilities | Warning | Al1503NormalizeWhitespaceAnalyzer
AL1702 | Usage | Disabled | Usage | Warning | Al1702AvoidNewtonsoftJsonAnalyzer
AL1703 | Style | Disabled | Style | Warning | Al1703UseImplicitTypeWhenApparentAnalyzer

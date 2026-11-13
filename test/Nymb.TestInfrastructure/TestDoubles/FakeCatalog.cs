using System.Collections.Immutable;
using Nymb.Parsing;
using Nymb.Parsing.SyntaxCatalogs;

namespace Nymb.TestInfrastructure.TestDoubles;

internal class FakeCatalog(ImmutableArray<SyntaxItem> syntaxItems) : SyntaxCatalogBase(syntaxItems);

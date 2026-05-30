namespace Lab8Petruchik.Core;

public sealed record RouteInfo(
    string Method,
    string Uri,
    string Controller,
    string Action,
    string Description
);

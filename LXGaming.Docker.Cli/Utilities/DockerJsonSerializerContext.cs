using System.Collections.Immutable;
using System.Text.Json.Serialization;
using Docker.DotNet.Models;

namespace LXGaming.Docker.Cli.Utilities;

[JsonSerializable(typeof(ImmutableArray<ContainerInspectResponse>))]
public partial class DockerJsonSerializerContext : JsonSerializerContext;
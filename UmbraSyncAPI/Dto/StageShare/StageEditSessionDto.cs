using MessagePack;
using UmbraSync.API.Data;

namespace UmbraSync.API.Dto.StageShare;

[MessagePackObject]
public class StageEditSessionDto
{
    [Key(0)] public Guid ShareId { get; set; }
    [Key(1)] public bool IsOpen { get; set; }
    [Key(2)] public List<UserData> Participants { get; set; } = [];
    [Key(3)] public int ContentRevision { get; set; }
    [Key(4)] public string LastEditorUid { get; set; } = string.Empty;
}

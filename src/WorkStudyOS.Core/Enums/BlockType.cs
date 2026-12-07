namespace WorkStudyOS.Core.Enums;

/// <summary>
/// The kind of a time block in a user's week.
/// Work/Class/Personal/Rest blocks are "busy" (no study scheduled).
/// StudyAvailable blocks are windows where study sessions may be placed.
/// </summary>
public enum BlockType
{
    Work = 0,
    Class = 1,
    Personal = 2,
    Rest = 3,
    StudyAvailable = 4
}

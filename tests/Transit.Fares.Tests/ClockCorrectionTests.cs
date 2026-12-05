using static Transit.Fares.Tests.TestTaps;

namespace Transit.Fares.Tests;

public class ClockCorrectionTests
{
    [Fact]
    public void Offset_Clock_Behind_Is_Positive()
    {
        var offset = ClockCorrection.Offset(sentAt: At(9, 50), receivedAt: At(10, 0));

        Assert.Equal(TimeSpan.FromMinutes(10), offset);
    }

    [Fact]
    public void Offset_Clock_Ahead_Is_Negative()
    {
        var offset = ClockCorrection.Offset(sentAt: At(10, 15), receivedAt: At(10, 0));

        Assert.Equal(TimeSpan.FromMinutes(-15), offset);
    }

    [Fact]
    public void Correct_Adds_Offset_To_Device_Time()
    {
        var corrected = ClockCorrection.Correct(At(8, 0), TimeSpan.FromMinutes(-15));

        Assert.Equal(At(7, 45), corrected);
    }

    [Fact]
    public void Correct_Device_Stuck_In_Year_2000_Recovers_Real_Time()
    {
        var sentAt = new DateTimeOffset(2000, 1, 1, 2, 0, 0, TimeSpan.Zero);
        var tappedAt = new DateTimeOffset(2000, 1, 1, 0, 30, 0, TimeSpan.Zero);

        var offset = ClockCorrection.Offset(sentAt, receivedAt: At(10, 0, 2));
        var corrected = ClockCorrection.Correct(tappedAt, offset);

        Assert.Equal(At(8, 30, 2), corrected);
    }

    [Fact]
    public void FindBackwardJumps_No_Taps_Returns_Empty()
    {
        Assert.Empty(ClockCorrection.FindBackwardJumps([]));
    }

    [Fact]
    public void FindBackwardJumps_Increasing_Times_Returns_Empty()
    {
        Assert.Empty(ClockCorrection.FindBackwardJumps([
            new(1, At(8, 0)),
            new(2, At(8, 30)),
            new(3, At(9, 0)),
        ]));
    }

    [Fact]
    public void FindBackwardJumps_Equal_Times_Is_Not_A_Jump()
    {
        Assert.Empty(ClockCorrection.FindBackwardJumps([
            new(1, At(8, 0)),
            new(2, At(8, 0)),
        ]));
    }

    [Fact]
    public void FindBackwardJumps_Returns_Seq_After_The_Jump()
    {
        var jumps = ClockCorrection.FindBackwardJumps([
            new(1, At(8, 0)),
            new(2, At(9, 0)),
            new(3, At(7, 0)),
        ]);

        Assert.Equal([3], jumps);
    }

    [Fact]
    public void FindBackwardJumps_Compares_With_Previous_Tap_Not_With_Latest_Time()
    {
        var jumps = ClockCorrection.FindBackwardJumps([
            new(1, At(9, 0)),
            new(2, At(8, 0)),
            new(3, At(8, 10)),
        ]);

        Assert.Equal([2], jumps);
    }

    [Fact]
    public void FindBackwardJumps_Orders_By_Seq_Not_By_Input_Order()
    {
        Assert.Empty(ClockCorrection.FindBackwardJumps([
            new(2, At(8, 30)),
            new(1, At(8, 0)),
            new(3, At(9, 0)),
        ]));
    }
}
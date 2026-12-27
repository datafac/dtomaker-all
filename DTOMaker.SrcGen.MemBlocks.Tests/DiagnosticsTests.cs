using DTOMaker.TestHelpers;
using Xunit;

namespace DTOMaker.SrcGen.MemBlocks.Tests
{
    public class DiagnosticsTests
    {
        [Fact]
        public void InvalidExtEntId()
        {
            string modelSource =
                """
                using System;
                using DataFac.Memory;
                using DTOMaker.Models;
                namespace MyOrg.Models
                {
                    [Entity("00000000-0000-0000-0000-000000000000")]
                    public interface IMyDTO : IEntityBase
                    {
                    }
                }
                """;

            new SourceGenerator().GenerateAndCheckLength(modelSource, 3, "DME03");
        }

        [Fact]
        public void DuplicateExtEntId()
        {
            string modelSource =
                """
                using System;
                using DataFac.Memory;
                using DTOMaker.Models;
                namespace MyOrg.Models
                {
                    [Entity("051e0d9d-f89b-4a87-8e66-ee7117c91d67")] public interface IMyDTO1 : IEntityBase { }
                    [Entity("051e0d9d-f89b-4a87-8e66-ee7117c91d67")] public interface IMyDTO2 : IEntityBase { }
                }
                """;

            new SourceGenerator().GenerateAndCheckLength(modelSource, 4, "DME12,DME12");
        }

        [Fact]
        public void MissingBaseEntity()
        {
            string modelSource =
                """
                using System;
                using DataFac.Memory;
                using DTOMaker.Models;
                namespace MyOrg.Models
                {
                    [Entity("f952b574-07e9-43b9-971d-7e3cf8492bc6")] public interface IMyDTO1 { }
                }
                """;

            new SourceGenerator().GenerateAndCheckLength(modelSource, 3, "DME14");
        }

        [Fact]
        public void MissingEntityTag()
        {
            string modelSource =
                """
                using System;
                using DataFac.Memory;
                using DTOMaker.Models;
                namespace MyOrg.Models
                {
                    public interface IMyDTO1 : IEntityBase { }

                    [Entity("cf93236c-417a-433b-b58f-987a6b75e3f9")]
                    public interface IMyDTO2 : IMyDTO1 { }
                }
                """;

            new SourceGenerator().GenerateAndCheckLength(modelSource, 3, "DME14");
        }

        [Fact]
        public void InvalidMemberId()
        {
            string modelSource =
                """
                using System;
                using DataFac.Memory;
                using DTOMaker.Models;
                namespace MyOrg.Models
                {
                    [Entity("4a812c30-23c7-4abd-8cfe-6cd4df749568")]
                    public interface IMyDTO : IEntityBase
                    {
                        [Member(0)] int  Field1 { get; set; }
                    }
                }
                """;

            new SourceGenerator().GenerateAndCheckLength(modelSource, 3, "DME04,DME11");
        }

        [Fact]
        public void InvalidMemberType()
        {
            string modelSource =
                """
                using System;
                using DataFac.Memory;
                using DTOMaker.Models;
                namespace MyOrg.Models
                {
                    [Entity("7411b2d0-7ca1-4bde-a9f6-e3b996e693d0")]
                    public interface IMyDTO : IEntityBase
                    {
                        [Member(1)] DayOfWeek Field1 { get; set; }
                    }
                }
                """;

                new SourceGenerator().GenerateAndCheckLength(modelSource, 3, "DME06,DME10");
        }

        [Fact]
        public void ValidCustomMemberType()
        {
            string modelSource =
                """
                using System;
                using DataFac.Memory;
                using DTOMaker.Models;
                namespace MyOrg.Models
                {
                    [Entity("1d30a6ba-fbce-4bf5-96ca-4d848fc488bd")]
                    public interface IMyDTO : IEntityBase
                    {
                        [Member(1, NativeType.Byte, typeof(DayOfWeekConverter))] DayOfWeek Field1 { get; set; }
                    }
                }
                """;

            new SourceGenerator().GenerateAndCheckLength(modelSource, 3, null);
        }

        [Fact]
        public void InvalidMemberSequence()
        {
            string modelSource =
                """
                using System;
                using DataFac.Memory;
                using DTOMaker.Models;
                namespace MyOrg.Models
                {
                    [Entity("42598eb9-9dcf-4ba4-8644-7470fa9710f3")]
                    public interface IMyDTO : IEntityBase
                    {
                        [Member(1)] int  Field1 { get; set; }
                        [Member(3)] int  Field3 { get; set; }
                    }
                }
                """;

            new SourceGenerator().GenerateAndCheckLength(modelSource, 3, "DME11");
        }

    }
}

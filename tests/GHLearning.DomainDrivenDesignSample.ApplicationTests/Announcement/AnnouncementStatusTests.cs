using GHLearning.DomainDrivenDesignSample.Domain.Announcement;
using GHLearning.DomainDrivenDesignSample.Domain.SeedWork;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;

namespace GHLearning.DomainDrivenDesignSample.ApplicationTests.Announcement;

public class AnnouncementStatusTests
{
	public static TheoryData<int, string> Statuses => new()
	{
		{ 1, "Draft" },
		{ 2, "Pending" },
		{ 3, "Published" },
		{ 4, "Archived" },
		{ 5, "Deleted" },
	};

	[Theory]
	[MemberData(nameof(Statuses))]
	public void Status_IsFoundByIdAndName(int id, string name)
	{
		var status = AnnouncementStatus.FromId(id);

		Assert.Equal(name, status.ToString());
		Assert.NotEmpty(status.ToDescription());
		Assert.Same(status, AnnouncementStatus.FromName(name.ToUpperInvariant()));
		Assert.Same(status, Enumeration.FromId<AnnouncementStatus>(id));
		Assert.Same(status, Enumeration.FromName<AnnouncementStatus>(name));
	}

	[Fact]
	public void UnknownStatus_IsRejected()
	{
		Assert.Throws<ArgumentException>(() => AnnouncementStatus.FromId(99));
		Assert.Throws<ArgumentException>(() => AnnouncementStatus.FromName("Unknown"));
		Assert.Throws<InvalidOperationException>(() => Enumeration.FromId<AnnouncementStatus>(99));
		Assert.Throws<InvalidOperationException>(() => Enumeration.FromName<AnnouncementStatus>("Unknown"));
	}

	[Fact]
	public void Statuses_AreComparedByTypeAndId()
	{
		var draft = AnnouncementStatus.Draft;

		Assert.Equal(5, Enumeration.GetAll(typeof(AnnouncementStatus)).Count());
		Assert.True(draft.Equals(AnnouncementStatus.FromId(1)));
		Assert.Equal(draft.GetHashCode(), AnnouncementStatus.FromId(1).GetHashCode());
		Assert.False(draft.Equals(AnnouncementStatus.Pending));
		Assert.False(draft.Equals(new DescriptionEnumeration(1, "Draft", "other type")));
		Assert.False(draft.Equals(null));
		Assert.False(draft.Equals("Draft"));
		Assert.True(draft.CompareTo(AnnouncementStatus.Pending) < 0);
		Assert.Throws<ArgumentException>(() => draft.CompareTo("Draft"));
	}

	[Theory]
	[MemberData(nameof(Statuses))]
	public void Serializer_StoresTheName(int id, string name)
	{
		var document = new BsonDocument();
		using (var writer = new BsonDocumentWriter(document))
		{
			writer.WriteStartDocument();
			writer.WriteName("status");
			new AnnouncementStatusSerializer().Serialize(BsonSerializationContext.CreateRoot(writer), default, AnnouncementStatus.FromId(id));
			writer.WriteEndDocument();
		}

		Assert.Equal(name, document["status"].AsString);
		Assert.Same(AnnouncementStatus.FromId(id), Deserialize(document));
	}

	[Fact]
	public void Serializer_RejectsUnknownNames()
		=> Assert.Throws<ArgumentOutOfRangeException>(() => Deserialize(new BsonDocument("status", "Unknown")));

	private static AnnouncementStatus Deserialize(BsonDocument document)
	{
		using var reader = new BsonDocumentReader(document);
		reader.ReadStartDocument();
		reader.ReadName("status");
		return new AnnouncementStatusSerializer().Deserialize(BsonDeserializationContext.CreateRoot(reader), default);
	}
}

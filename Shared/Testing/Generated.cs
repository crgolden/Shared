namespace Shared.Testing;

using System.Data.Common;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using JetBrains.Annotations;
using Shared.Domain;

[PublicAPI]
public static class Generated
{
    public const byte IdentityV3HashFormatMarker = 0x01;

    public const int IdentityV3HashLength = 61;

    private const int SmallestBlankLength = 1;
    private const int LargestBlankLength = 4;
    private const int LargestPrice = 1000;
    private const int PriceDecimalPlaces = 2;
    private const int ProductNameFirstWordLength = 5;
    private const int ProductNameSecondWordLength = 7;
    private const int BrandLength = 6;
    private const int ModelNumberPrefixLength = 3;
    private const int ModelNumberSuffixLength = 5;
    private const int CategoryLength = 8;
    private const int HostLength = 12;
    private const int PathLength = 6;
    private const int SmallestMinutesAgo = 1;
    private const int LargestMinutesAgo = 100000;
    private const int SmallestOffsetHours = 1;
    private const int LargestOffsetHours = 13;
    private const int SmallestZip = 10000;
    private const int LargestZip = 100000;
    private const int CityLength = 9;
    private const int SmallestStreetNumber = 100;
    private const int LargestStreetNumber = 10000;
    private const int StreetNameLength = 10;
    private const int DescriptionFirstWordLength = 7;
    private const int DescriptionSecondWordLength = 9;
    private const int DescriptionThirdWordLength = 5;
    private const int SmallestAreaCode = 200;
    private const int LargestAreaCode = 1000;
    private const int SmallestLineNumber = 1000;
    private const int LargestLineNumber = 10000;
    private const int EmailLocalPartLength = 10;
    private const int EmailDomainLength = 8;
    private const string OneOfEveryCharacterClass = "Aa1!";
    private const int SmallestPasswordTailLength = 6;
    private const int LargestPasswordTailLength = 12;
    private const int DaysInWeek = 7;
    private const int HostLabelLength = 8;
    private const char FirstLetter = 'a';
    private const char FirstLetterOfSecondHalf = 'n';
    private const char LastLetter = 'z';
    private const int NameFirstWordLength = 6;
    private const int NameSecondWordLength = 8;
    private const int SlugFirstWordLength = 6;
    private const int SlugSecondWordLength = 8;
    private const int LanguageLength = 7;
    private const int WebsiteHostLength = 12;
    private const int FailureTokenLength = 10;
    private const int SmallestUnparseableStateCodeLength = 3;
    private const int LargestUnparseableStateCodeLength = 10;
    private const double SmallestLatitude = -90.0;
    private const double LatitudeSpan = 180.0;
    private const double SmallestLongitude = -180.0;
    private const double LongitudeSpan = 360.0;
    private const int CoordinateDecimalPlaces = 6;
    private const int HoursInDay = 24;
    private const int MinutesInHour = 60;
    private const char FirstUppercaseLetter = 'A';
    private const char LastUppercaseLetter = 'Z';
    private const string EnvironmentVariableNamePrefix = "CRGOLDEN_TESTING_";
    private const int EnvironmentVariableNameLength = 12;
    private const int SmallestCount = 1;
    private const int LargestCount = 1000;
    private const int LargestCountCeiling = 10000;
    private const double LargestPercent = 100.0;
    private const int PercentDecimalPlaces = 2;
    private const int SmallestPercentCeiling = 101;
    private const int LargestPercentCeiling = 1000;
    private const int TextLength = 12;
    private const string Punctuation = "!@#$%^&*()-_=+[]{};:,.<>/?|~";
    private const int UspsStateCodeLength = 2;
    private const int SmallestTitleSerial = 10000;
    private const int LargestTitleSerial = 100000;
    private const int SmallestOtherTokenLength = 4;
    private const int LargestOtherTokenLength = 12;
    private const int SmallestUndefinedOffset = 1;
    private const int LargestUndefinedOffset = 100;
    private const int LargestPageMultiple = 200;
    private const int TenthsPerUnit = 10;
    private const int LargestScoreStepAbove = 6;
    private const int LargestScoreStepBelow = 6;
    private const string UserAgentTagVersion = "1.0";
    private const int LargestDisplayPriceUnits = 1000;
    private const int DecimalBase = 10;
    private const char FirstDigit = '0';
    private const char LastDigit = '9';
    private const int EarliestInstantYear = 2020;
    private const int InstantYearSpan = 10;
    private const int MonthsInYear = 12;
    private const int DaysInShortestMonth = 28;
    private const int SecondsInMinute = 60;
    private const int TitleLengthPerSuffixLetter = 4;
    private const double SmallestFractionAboveHalf = 0.55;
    private const double FractionAboveHalfSpan = 0.4;
    private const int DaysInDecember = 31;
    private const double BinaryFractionsPerSecond = 1024.0;
    private const long LargestDownloadGibibytes = 50;
    private const long BytesInGibibyte = 1_073_741_824;
    private const string RetailPublisherPrefix = "UP";
    private const string InternalPublisherPrefix = "IP";
    private const int PublisherDigitCount = 4;
    private const string Ps3TitleIdPrefix = "BLUS";
    private const string NonTitleIdPrefix = "NPIA";
    private const string TrophySetPrefix = "NPWR";
    private const string TitleIdSuffix = "_00";
    private const int ProductLabelLength = 16;
    private const string HostKeyword = "Host";
    private const string DatabaseKeyword = "Database";
    private const string UsernameKeyword = "Username";
    private const string PasswordKeyword = "Password";
    private const int LargestOpenCriticScore = 100;
    private const double LargestStarRating = 5.0;
    private const int StarRatingDecimalPlaces = 2;
    private const int EarliestReleaseDateYear = 2000;
    private const int ReleaseDateDaySpan = 9000;
    private const int NonLatinNameLength = 8;
    private const int FirstIdeograph = 0x4E00;
    private const int LastIdeograph = 0x9FFF;
    private const int HundredthsInHalf = 50;
    private const double HundredthsPerUnit = 100.0;
    private const int ConfidenceDecimalPlaces = 2;
    private const int GeocodedLatitudeSpan = 40;
    private const int GeocodedLongitudeSpan = 100;
    private const int GeocodedDecimalPlaces = 4;
    private const int FirstLateWeekDay = 3;
    private const long EarliestAccessTokenExpiry = 1_700_000_000;
    private const long EarliestRefreshTokenExpiry = 1_800_000_000;
    private const int TokenExpirySpanSeconds = 100_000;
    private const double LargestRadiusMiles = 500.0;
    private const int RadiusDecimalPlaces = 2;
    private const double LargestLatitude = 90.0;
    private const int LargestOffsetSteps = 1000;
    private const decimal OffsetStepsPerUnit = 10000m;
    private const int NumericSubjectDigitCount = 21;
    private const string RsaAlgorithmPrefix = "RS";
    private const int SmallestDigestBits = 256;
    private const int LargestDigestBits = 512;
    private const int VerificationCodeLimit = 1_000_000;
    private const int PagePunctuationLength = 4;
    private const char FirstPagePunctuation = '!';
    private const char LastPagePunctuation = '-';
    private const int SmallestCodePointRunLength = 6;
    private const int LargestCodePointRunLength = 12;
    private const int PasskeyCredentialIdLength = 16;
    private const string PublicKeyCredentialType = "public-key";
    private const decimal LargestStoredPercent = 100m;
    private const int SmallestUnprivilegedPort = 1024;
    private const int ProductModelPrefixLength = 2;
    private const int SmallestProductModelNumber = 10;
    private const int LargestProductModelNumber = 100;
    private const string CentsPerUnitRefusal = "A display price has a power-of-ten number of cents per unit.";
    private const string FixedPointFormat = "F";
    private const string ExampleDomainSuffix = ".example";
    private const string EmailAddressSuffix = ".invalid";
    private const string StreetSuffix = " street";
    private const string FailureMessagePrefix = "failure-";
    private const int DisplayNameSecondPartLength = 8;
    private const int DisplayNameFirstPartLength = 6;
    private const int SmallestClaimValueLength = 6;
    private const int ClaimValueLengthLimit = 14;
    private const int SmallestPropertyValueLength = 6;
    private const int PropertyValueLengthLimit = 14;
    private const int SmallestSecretValueLength = 12;
    private const int SecretValueLengthLimit = 24;
    private const int SmallestPersonNameLength = 4;
    private const int PersonNameLengthLimit = 10;
    private const int PictureAddressSecondPartLength = 6;
    private const int PictureAddressFirstPartLength = 10;
    private const string PictureAddressInfix = ".test/";
    private const string PictureAddressSuffix = ".jpg";
    private const int LowercaseLetterLength = 1;
    private const int GameTitleSecondPartLength = 8;
    private const int GameTitleFirstPartLength = 5;
    private const string TokenPrefix = "token-";
    private const int SmallestRequestQuota = 2;
    private const int RequestQuotaLimit = 10;
    private const int NormalizedTitleLength = 12;
    private const int LongTitleLength = 24;
    private const int PublisherSecondPartLength = 9;
    private const int PublisherFirstPartLength = 6;
    private const int GenreLength = 9;
    private const int TagWithoutAMultiplayerKeywordLength = 9;
    private const int FranchiseNameSecondPartLength = 7;
    private const int FranchiseNameFirstPartLength = 4;
    private const int RulePriorityLimit = 100;
    private const int GenrePriorityRankLimit = 10;
    private const int PositiveRankGapLimit = 10;
    private const string FingerprintPrefix = "fingerprint-";
    private const int OpenCriticTierLength = 8;
    private const string OpenCriticTierPrefix = "tier-";
    private const int ContentRatingLength = 6;
    private const string ContentRatingPrefix = "rating-";
    private const int RatingAuthorityLength = 8;
    private const string RatingAuthorityPrefix = "authority-";
    private const int CoverImageAddressSecondPartLength = 8;
    private const int CoverImageAddressFirstPartLength = 10;
    private const string CoverImageAddressSuffix = ".png";
    private const int TextShorterThanATitleIdPrefixLengthLimit = 4;
    private const int ConceptNumericIdLimit = 100_000_000;
    private const int ConceptTypeLength = 6;
    private const string ConceptTypePrefix = "concepttype-";
    private const int ReleaseDateTypeLength = 6;
    private const string ReleaseDateTypePrefix = "releasetype-";
    private const int ContentRatingDescriptionLength = 8;
    private const string ContentRatingDescriptionPrefix = "rated ";
    private const int ImageTypeLength = 6;
    private const string ImageTypePrefix = "imagetype-";
    private const int CompatibilityNoticeTypeLength = 6;
    private const string CompatibilityNoticeTypePrefix = "noticetype-";
    private const int NonNumericTokenLength = 8;
    private const string NonNumericTokenPrefix = "count-";
    private const int SmallestMultiplayerPlayerCount = 2;
    private const int MultiplayerPlayerCountLimit = 100;
    private const int MinimumAgeLimit = 21;
    private const int SmallestReleaseTimestamp = 1;
    private const int ReleaseTimestampLimit = 3_650;
    private const int SmallestExpiresInSeconds = 60;
    private const int ExpiresInSecondsLimit = 86_400;
    private const int SmallestRateLimitMaxRequests = 2;
    private const int RateLimitMaxRequestsLimit = 20;
    private const int SmallestRateLimitWindowSeconds = 30;
    private const int RateLimitWindowSecondsLimit = 900;
    private const int SmallestSecondsUntilTheWindowHasRoom = 1;
    private const int SecondsUntilTheWindowHasRoomLimit = 30;
    private const int SmallestSecondsAgoInsideAMinuteWindow = 1;
    private const int SecondsAgoInsideAMinuteWindowLimit = 60;
    private const int SmallTokenEstimateLimit = 100;
    private const int SmallestNonZeroUtcOffset = 1;
    private const int NonZeroUtcOffsetLimit = 13;
    private const int SmallestConceptId = 10_000_000;
    private const int ConceptIdLimit = 100_000_000;
    private const int SmallestConceptIdSortingFirst = 10_000_000;
    private const int ConceptIdSortingFirstLimit = 50_000_000;
    private const int SmallestConceptIdSortingLast = 50_000_000;
    private const int ConceptIdSortingLastLimit = 100_000_000;
    private const int OverrideNameLength = 10;
    private const string OverrideNamePrefix = "override ";
    private const int EditionKeywordSecondPartLength = 6;
    private const int EditionKeywordFirstPartLength = 4;
    private const int EditionRankLimit = 10;
    private const string EntitlementIdPrefix = "entitlement-";
    private const string ProductIdPrefix = "product-";
    private const string SkuIdPrefix = "sku-";
    private const int PackageTypeLength = 4;
    private const string PackageTypePrefix = "package-";
    private const int GameTypeLength = 4;
    private const string GameTypePrefix = "gametype-";
    private const int PlatformIdLength = 4;
    private const string PlatformIdPrefix = "platform-";
    private const int EntitlementIdPrefixLength = 6;
    private const int JsonPropertyNameLength = 9;
    private const int BlankRunLengthLimit = 4;
    private const string AccessTokenPrefix = "access-";
    private const string RefreshTokenPrefix = "refresh-";
    private const string NpssoPrefix = "npsso-";
    private const string AuthorizationCodePrefix = "code-";
    private const string RequestPathPrefix = "path-";
    private const string RapidApiKeyPrefix = "rapidapi-key-";
    private const string RawgApiKeyPrefix = "rawg-key-";
    private const string OpenAIApiKeyPrefix = "openai-key-";
    private const string RedisPasswordPrefix = "redis-password-";
    private const string ResendApiTokenPrefix = "resend-token-";
    private const int ProviderBaseAddressUnderAPathPrefixLength = 4;
    private const int SmallestRetryAfterSeconds = 1;
    private const int RetryAfterSecondsLimit = 600;
    private const int EntitlementsBeyondTheLimitLimit = 10_000;
    private const int SmallestUnexpiredAccessTokenExpiry = 600;
    private const int UnexpiredAccessTokenExpiryLimit = 90_000;
    private const int SmallestStoredRefreshTokenExpiry = 1;
    private const int StoredRefreshTokenExpiryLimit = 60;
    private const int SmallestClientErrorStatusCode = 400;
    private const int ClientErrorStatusCodeLimit = 500;
    private const int SmallestServerErrorStatusCode = 500;
    private const int ServerErrorStatusCodeLimit = 600;
    private const int SmallestMultiGenreCount = 2;
    private const int MultiGenreCountLimit = 5;
    private const int SmallestPunctuationRunLength = 2;
    private const int PunctuationRunLengthLimit = 6;
    private const string UpstreamErrorBodyPrefix = "upstream-failure-";
    private const string RejectionMessagePrefix = "rejected-";
    private const int SmallestRefreshTokenExpiresInSeconds = 86_400;
    private const int RefreshTokenExpiresInSecondsLimit = 5_184_000;
    private const string GameNamePrefix = "Game ";
    private const int RawgGameIdLimit = 1_000_000;
    private const int OpenCriticGameIdLimit = 1_000_000;
    private const int PsnRatingCountLimit = 1_000_000;
    private const int GenreDisplayNameSecondPartLength = 7;
    private const int GenreDisplayNameFirstPartLength = 6;
    private const int SmallestReleaseYear = 1990;
    private const int ReleaseYearLimit = 2030;
    private const int ErrorMessageLength = 10;
    private const string ErrorMessagePrefix = "failure-";
    private const string SettingKeyPrefix = "Setting";
    private const string FieldNamePrefix = "field";
    private const string FieldValuePrefix = "value";
    private const string EmailSubjectPrefix = "Subject ";
    private const string HtmlBodyPrefix = "<p>";
    private const string HtmlBodySuffix = "</p>";
    private const string GroupKeyPrefix = "group-";
    private const int TrophyProgressLimit = 100;
    private const int PublisherPatternLength = 8;
    private const int ChurchNameLength = 12;
    private const string ChurchNamePrefix = "church";
    private const string StreetNameSuffix = " Street";
    private const int SmallestHouseNumber = 100;
    private const int HouseNumberLimit = 9999;
    private const int SmallestChurchCountSharingABucket = 3;
    private const int ChurchCountSharingABucketLimit = 41;
    private const int LettersOnlyTokenLength = 8;
    private const int DigitsOnlyTokenLength = 8;
    private const int DigitsOnlyNameLength = 16;
    private const int CampusNameLength = 12;
    private const string CampusNamePrefix = "campus";
    private const int FullStateNameLength = 10;
    private const string FullStateNamePrefix = "state";
    private const int SmallestNteeCode = 10;
    private const int NteeCodeLimit = 100;
    private const string NteeCodePrefix = "X";
    private const int OverflowMarginLimit = 100;
    private const long SmallestOverlongZipDigits = 100_000_000_000L;
    private const long OverlongZipDigitsLimit = 1_000_000_000_000L;
    private const int ProseWithoutJsonSecondPartLength = 6;
    private const int ProseWithoutJsonFirstPartLength = 10;
    private const string ProseWithoutJsonPrefix = "prose ";
    private const int ProseWithoutAPhoneNumberThirdPartLength = 10;
    private const int ProseWithoutAPhoneNumberSecondPartLength = 7;
    private const int ProseWithoutAPhoneNumberFirstPartLength = 6;
    private const int BlobPathSecondPartLength = 10;
    private const int BlobPathFirstPartLength = 2;
    private const string BlobPathSuffix = ".html";
    private const string HostPrefix = "host";
    private const int MinistryNameLength = 12;
    private const string MinistryNamePrefix = "ministry";
    private const int MinistryDescriptionLength = 12;
    private const string MinistryDescriptionPrefix = "description";
    private const int ChurchServiceDescriptionLength = 12;
    private const string ChurchServiceDescriptionPrefix = "service";
    private const int DenominationNameLength = 12;
    private const string DenominationNamePrefix = "denomination";
    private const int LanguageNameLength = 8;
    private const string LanguageNamePrefix = "language";
    private const int SmallestOutOfRangeLatitude = 91;
    private const int OutOfRangeLatitudeLimit = 1000;
    private const int SmallestJobTimeBudgetAllowance = 60;
    private const int JobTimeBudgetAllowanceLimit = 3_600;
    private const int JobRunSeqLimit = 1000;
    private const int SmallestBatchLimitAboveAFewCandidates = 10;
    private const int BatchLimitAboveAFewCandidatesLimit = 1000;
    private const int SmallestPreviousSitemapChunkCount = 2;
    private const int PreviousSitemapChunkCountLimit = 10;
    private const int MetacriticScoreLimit = 101;
    private const int RawgPlatformIdLimit = 1_000;
    private const string RawgPlatformNamePrefix = "platform";
    private const string EsrbRatingNamePrefix = "esrb";
    private const string UnknownSslModeSpellingPrefix = "sslmode";
    private const string PostgresIdentifierPrefix = "id";
    private const int SmallestReGeocodeBatchSize = 10;
    private const int ReGeocodeBatchSizeLimit = 500;
    private const int SmallestConsecutiveFailureCount = 2;
    private const int ConsecutiveFailureCountLimit = 20;
    private const string HtmlDocumentPrefix = "<html><h1>";
    private const string HtmlDocumentSuffix = "</h1></html>";
    private const string PlaintextSecretPrefix = "secret-";
    private const int MalformedJsonLength = 8;
    private const int SmallestHeartbeatInterval = 1;
    private const int HeartbeatIntervalLimit = 3_600;
    private const int SmallestScheduleDriftBeyondTolerance = 1;
    private const int ScheduleDriftBeyondToleranceLimit = 10_080;
    private const int SmallestKeywordLength = 4;
    private const int KeywordLengthLimit = 12;
    private const int PunctuationTokenLengthLimit = 4;
    private const int NonGuidSubjectLength = 12;
    private const string NonGuidSubjectPrefix = "user-";
    private const int RowCountLimit = 1000;
    private const int PageLimit = 50;
    private const int PageSizeLimit = 100;
    private const int AttributeKeyLength = 11;
    private const int AttributeSourceLength = 10;
    private const int UserNameLength = 9;
    private const int TaggedEmailAddressThirdPartLength = 8;
    private const int TaggedEmailAddressSecondPartLength = 4;
    private const int TaggedEmailAddressFirstPartLength = 6;
    private const int NonAsciiEmailAddressThirdPartLength = 7;
    private const int NonAsciiEmailAddressSecondPartLength = 4;
    private const int NonAsciiEmailAddressFirstPartLength = 5;
    private const int ProviderKeyLength = 16;
    private const int ClaimTypeLength = 7;
    private const int RoleNameLength = 8;
    private const int GivenNameLength = 7;
    private const int EntityIdLimit = 100_000;
    private const int RequestIdLength = 12;
    private const int ClientIdentifierLength = 10;
    private const string ClientIdentifierPrefix = "client-";
    private const int ClientNameSecondPartLength = 7;
    private const int ClientNameFirstPartLength = 5;
    private const int ApiResourceNameLength = 8;
    private const string ApiResourceNamePrefix = "api-";
    private const int ScopeNameLength = 8;
    private const string ScopeNamePrefix = "scope-";
    private const int ApiScopeNameLength = 5;
    private const int PropertyKeyLength = 9;
    private const int GrantTypeLength = 11;
    private const int ExternalHostLength = 10;
    private const int CallbackAddressLength = 7;
    private const int SchemeNameLength = 10;
    private const int NamespacedEntityIdSecondPartLength = 8;
    private const int NamespacedEntityIdFirstPartLength = 6;
    private const string NamespacedEntityIdPrefix = "urn:";
    private const int LocalPathLength = 8;
    private const int ModelStateKeyLength = 7;
    private const int RecoveryCodeCountLimit = 11;
    private const int ValidationMessageSecondPartLength = 9;
    private const int ValidationMessageFirstPartLength = 6;
    private const int FirstAlphabeticalNameLength = 9;
    private const int LastAlphabeticalNameLength = 9;
    private const int ActivitySourceNameSecondPartLength = 6;
    private const int ActivitySourceNameFirstPartLength = 6;
    private const int ActivityNameSecondPartLength = 9;
    private const int ActivityNameFirstPartLength = 5;
    private const int IPv4AddressBytesLength = 4;
    private const int CredentialIdBytesLength = 16;
    private const int PublicKeyBytesLength = 32;
    private const int AttestationObjectBytesLength = 24;
    private const int ClientDataJsonBytesLength = 26;
    private const int TenantNameLength = 8;
    private const int ButtonValueLength = 6;
    private const int PasskeyActionLength = 6;
    private const int AttributeNameLength = 7;
    private const int AttributeValueLength = 10;
    private const int ButtonLabelLength = 9;
    private const int PolicyDirectiveSourceLength = 9;
    private const int OverlongDisplayNameLength = 80;
    private const int PageNameLength = 8;
    private const int DifferentPageNameLength = 8;
    private const int PathSegmentLength = 6;
    private const int PunctuatedPageNameLength = 6;
    private const int SmallestOverlongPageNameLength = 600;
    private const int OverlongPageNameLengthLimit = 1_200;
    private const int WhitespaceValueLengthLimit = 6;
    private const int SmallestOverlongValueLength = 5_000;
    private const int OverlongValueLengthLimit = 10_000;
    private const int SmallestUtcInstant = 1;
    private const int UtcInstantLimit = 100_000;
    private const int SmallestUtcInstantBefore = 1;
    private const int UtcInstantBeforeLimit = 100_000;
    private const int BrowserUserAgentSecondPartLength = 8;
    private const int BrowserUserAgentFirstPartLength = 12;
    private const string BrowserUserAgentPrefix = "Mozilla/5.0 (";
    private const string BrowserUserAgentSuffix = "/1.0";
    private const int RecaptchaTokenLength = 16;
    private const int RecaptchaSecretKeyLength = 24;
    private const int RecaptchaSiteKeyLength = 12;
    private const int CanonicalTitleLength = 5;
    private const int CanonicalTitleContainingLength = 5;
    private const int OwnedEditionLength = 8;
    private const string OwnedEditionPrefix = "edition-";
    private const int JobSeqLimit = 100;
    private const int SmallestLiveLease = 5;
    private const int LiveLeaseLimit = 60;
    private const int SmallestUtcTimestampAtSecondPrecision = 1;
    private const int UtcTimestampAtSecondPrecisionLimit = 3_650;
    private const int TransportFailureMessageLength = 10;
    private const string TransportFailureMessagePrefix = "transport-failure-";
    private const int MonitoredServiceDescriptionLength = 10;
    private const string MonitoredServiceDescriptionPrefix = "description-";
    private const int ServiceAddressLength = 12;
    private const int UnexpectedHealthBodyLength = 8;
    private const int HostnameLength = 12;
    private const int CallbackPathLength = 8;
    private const int SmallestPingInterval = 1;
    private const int PingIntervalLimit = 3_600;
    private const int MonitoredServiceNameSecondPartLength = 7;
    private const int MonitoredServiceNameFirstPartLength = 5;
    private const int DatabaseNameLength = 8;
    private const int SqlLoginLength = 6;
    private const int ChatTitleSecondPartLength = 7;
    private const int ChatTitleFirstPartLength = 5;
    private const int ModelNameSecondPartLength = 4;
    private const int ModelNameFirstPartLength = 4;
    private const int SmallestMaxOutputTokenCount = 256;
    private const int MaxOutputTokenCountLimit = 4096;
    private const int InstructionsSecondPartLength = 6;
    private const int InstructionsFirstPartLength = 8;
    private const int SortedSetScoreLimit = 1_000_000;
    private const int RedisListLengthLimit = 100;
    private const int ResponseIdLength = 12;
    private const string ResponseIdPrefix = "resp_";
    private const int NonGuidSortedSetMemberLength = 12;
    private const int UnparseableTimestampLength = 9;
    private const int MessageTextSecondPartLength = 9;
    private const int MessageTextFirstPartLength = 6;
    private const int LatencyMillisecondsLimit = 1000;
    private const int RequestActivityNameLength = 6;
    private const string RequestActivityNamePrefix = "GET /";
    private const int WorkActivityNameThirdPartLength = 6;
    private const int WorkActivityNameSecondPartLength = 5;
    private const int WorkActivityNameFirstPartLength = 7;
    private const int SmallestUnixSeconds = 1;
    private const int UnixSecondsLimit = 10_000_000;
    private const int OpenApiDocumentNameLength = 4;
    private const int RoutePrefixLength = 5;
    private const int EntitySetNameLength = 9;
    private const int MalformedGuidSecondPartLength = 4;
    private const int MalformedGuidFirstPartLength = 8;
    private const int UppercaseMarkerLength = 4;
    private const int TimeoutMessageLength = 10;
    private const string TimeoutMessagePrefix = "timeout-";
    private const string UppercaseSortingNamePrefix = "Z";
    private const string LowercaseSortingNamePrefix = "a";
    private const int SingleArgumentFormatSecondPartLength = 6;
    private const int SingleArgumentFormatFirstPartLength = 8;

    private static readonly string HttpsPrefix = Uri.UriSchemeHttps + Uri.SchemeDelimiter;

    public static string LoopbackHost => IPAddress.Loopback.ToString();

    public static string LowercaseToken(int length) =>
        string.Concat(Enumerable.Range(0, length).Select(_ => (char)Random.Shared.Next(FirstLetter, LastLetter + 1)));

    public static string NewBlank() =>
        new string(' ', Random.Shared.Next(SmallestBlankLength, LargestBlankLength));

    public static string NewProductName() =>
        $"{LowercaseToken(ProductNameFirstWordLength)} {LowercaseToken(ProductNameSecondWordLength)}";

    public static string NewBrand() => LowercaseToken(BrandLength);

    public static string NewModelNumber() =>
        $"{LowercaseToken(ModelNumberPrefixLength)}-{LowercaseToken(ModelNumberSuffixLength)}";

    public static string NewCategory() => LowercaseToken(CategoryLength);

    public static decimal NewPrice() =>
        Math.Round((decimal)(Random.Shared.NextDouble() * LargestPrice), PriceDecimalPlaces);

    public static Uri NewManualUrl() =>
        new Uri($"{HttpsPrefix}{LowercaseToken(HostLength)}{ExampleDomainSuffix}/{LowercaseToken(PathLength)}");

    public static Guid NewUserId() => Guid.NewGuid();

    public static DateTimeOffset NewUtcTimestamp() =>
        DateTimeOffset.UtcNow.AddMinutes(-Random.Shared.Next(SmallestMinutesAgo, LargestMinutesAgo));

    public static DateTimeOffset NewTimestampWithNonZeroOffset() =>
        NewUtcTimestamp().ToOffset(TimeSpan.FromHours(-Random.Shared.Next(SmallestOffsetHours, LargestOffsetHours)));

    public static string NewEmailAddress() =>
        $"{LowercaseToken(EmailLocalPartLength)}@{LowercaseToken(EmailDomainLength)}{EmailAddressSuffix}";

    public static string NewPassword() =>
        OneOfEveryCharacterClass
        + LowercaseToken(Random.Shared.Next(SmallestPasswordTailLength, LargestPasswordTailLength));

    public static string NewPhoneNumber() =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"{Random.Shared.Next(SmallestAreaCode, LargestAreaCode)}-{Random.Shared.Next(SmallestAreaCode, LargestAreaCode)}-{Random.Shared.Next(SmallestLineNumber, LargestLineNumber)}");

    public static string NewCity() => LowercaseToken(CityLength);

    public static string NewStreet() =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"{Random.Shared.Next(SmallestStreetNumber, LargestStreetNumber)} {LowercaseToken(StreetNameLength)}{StreetSuffix}");

    public static string NewZip() =>
        Random.Shared.Next(SmallestZip, LargestZip).ToString(CultureInfo.InvariantCulture);

    public static string NewDescription() =>
        $"{LowercaseToken(DescriptionFirstWordLength)} {LowercaseToken(DescriptionSecondWordLength)} {LowercaseToken(DescriptionThirdWordLength)}";

    public static byte NewDayOfWeek() => (byte)Random.Shared.Next(0, DaysInWeek);

    public static string NewHostLabel() => LowercaseToken(HostLabelLength);

    public static string NewTokenFromFirstHalfOfAlphabet(int length) =>
        string.Concat(
            Enumerable.Range(0, length).Select(_ => (char)Random.Shared.Next(FirstLetter, FirstLetterOfSecondHalf)));

    public static string NewTokenFromSecondHalfOfAlphabet(int length) =>
        string.Concat(
            Enumerable.Range(0, length).Select(_ => (char)Random.Shared.Next(FirstLetterOfSecondHalf, LastLetter + 1)));

    public static string NewName() => $"{LowercaseToken(NameFirstWordLength)} {LowercaseToken(NameSecondWordLength)}";

    public static string NewSlug() => $"{LowercaseToken(SlugFirstWordLength)}-{LowercaseToken(SlugSecondWordLength)}";

    public static string NewLanguage() => LowercaseToken(LanguageLength);

    public static string NewWebsite() => $"{HttpsPrefix}{LowercaseToken(WebsiteHostLength)}{ExampleDomainSuffix}";

    public static string NewFailureMessage() => $"{FailureMessagePrefix}{LowercaseToken(FailureTokenLength)}";

    public static string NewFailureReason() => NewFailureMessage();

    public static string NewUnparseableStateCode() =>
        LowercaseToken(Random.Shared.Next(SmallestUnparseableStateCodeLength, LargestUnparseableStateCodeLength));

    public static double NewLatitude() =>
        Math.Round((Random.Shared.NextDouble() * LatitudeSpan) + SmallestLatitude, CoordinateDecimalPlaces);

    public static double NewLongitude() =>
        Math.Round((Random.Shared.NextDouble() * LongitudeSpan) + SmallestLongitude, CoordinateDecimalPlaces);

    public static TimeOnly NewTimeOfDay() =>
        new TimeOnly(Random.Shared.Next(0, HoursInDay), Random.Shared.Next(0, MinutesInHour));

    public static decimal NewRoundedFraction(int decimalPlaces) =>
        Math.Round((decimal)Random.Shared.NextDouble(), decimalPlaces);

    public static Guid NewChurchId() => Guid.NewGuid();

    public static string UppercaseToken(int length) =>
        string.Concat(
            Enumerable.Range(0, length).Select(_ => (char)Random.Shared.Next(FirstUppercaseLetter, LastUppercaseLetter + 1)));

    public static string NewEnvironmentVariableName() =>
        $"{EnvironmentVariableNamePrefix}{UppercaseToken(EnvironmentVariableNameLength)}";

    public static int NewCount() => Random.Shared.Next(SmallestCount, LargestCount);

    public static int NewCountCeiling() => Random.Shared.Next(LargestCount, LargestCountCeiling);

    public static double NewPercent() =>
        Math.Round(Random.Shared.NextDouble() * LargestPercent, PercentDecimalPlaces);

    public static double NewPercentCeiling() => Random.Shared.Next(SmallestPercentCeiling, LargestPercentCeiling);

    public static string NewText() => LowercaseToken(TextLength);

    public static string NewUnparseableNumber() => LowercaseToken(TextLength);

    public static string Padded(string value) => $"{NewBlank()}{value}{NewBlank()}";

    public static string NewDisplayName() => $"{LowercaseToken(DisplayNameFirstPartLength)} {LowercaseToken(DisplayNameSecondPartLength)}";

    public static string NewClaimValue() => LowercaseToken(Random.Shared.Next(SmallestClaimValueLength, ClaimValueLengthLimit));

    public static string NewPropertyValue() => LowercaseToken(Random.Shared.Next(SmallestPropertyValueLength, PropertyValueLengthLimit));

    public static string NewSecretValue() => LowercaseToken(Random.Shared.Next(SmallestSecretValueLength, SecretValueLengthLimit));

    public static string NewPersonName() => LowercaseToken(Random.Shared.Next(SmallestPersonNameLength, PersonNameLengthLimit));

    public static string NewExternalSubject() => Guid.NewGuid().ToString();

    public static string NewPictureAddress() => $"{HttpsPrefix}{LowercaseToken(PictureAddressFirstPartLength)}{PictureAddressInfix}{LowercaseToken(PictureAddressSecondPartLength)}{PictureAddressSuffix}";

    public static string NewLowercaseLetter() => LowercaseToken(LowercaseLetterLength);

    public static string NewGameTitle() => $"{LowercaseToken(GameTitleFirstPartLength)} {LowercaseToken(GameTitleSecondPartLength)}";

    public static string NewToken() => $"{TokenPrefix}{Guid.NewGuid():N}";

    public static int NewRequestQuota() => Random.Shared.Next(SmallestRequestQuota, RequestQuotaLimit);

    public static DateTimeOffset NewInstantInsideAMonth() =>
        new(
            EarliestInstantYear + Random.Shared.Next(InstantYearSpan),
            Random.Shared.Next(1, MonthsInYear + 1),
            Random.Shared.Next(1, DaysInShortestMonth),
            Random.Shared.Next(HoursInDay),
            Random.Shared.Next(MinutesInHour),
            Random.Shared.Next(SecondsInMinute),
            TimeSpan.Zero);

    public static string NewNormalizedTitle() => LowercaseToken(NormalizedTitleLength);

    public static string NewLongTitle() => NewTokenFromFirstHalfOfAlphabet(LongTitleLength);

    public static string WithAnEditionSuffix(string title)
    {
        ArgumentNullException.ThrowIfNull(title);
        return $"{title} {NewTokenFromSecondHalfOfAlphabet(title.Length / TitleLengthPerSuffixLetter)}";
    }

    public static string NewPublisher() => $"{LowercaseToken(PublisherFirstPartLength)} {LowercaseToken(PublisherSecondPartLength)}";

    public static string NewGenre() => LowercaseToken(GenreLength).ToUpperInvariant();

    public static string NewTagWithoutAMultiplayerKeyword() => NewTokenFromFirstHalfOfAlphabet(TagWithoutAMultiplayerKeywordLength);

    public static string NewFranchiseName() => $"{LowercaseToken(FranchiseNameFirstPartLength)} {LowercaseToken(FranchiseNameSecondPartLength)}";

    public static int NewRulePriority() => Random.Shared.Next(1, RulePriorityLimit);

    public static int NewGenrePriorityRank() => Random.Shared.Next(GenrePriorityRankLimit);

    public static int NewPositiveRankGap() => Random.Shared.Next(1, PositiveRankGapLimit);

    public static string NewFingerprint() => $"{FingerprintPrefix}{Guid.NewGuid():N}";

    public static string NewOpenCriticTier() => $"{OpenCriticTierPrefix}{LowercaseToken(OpenCriticTierLength)}";

    public static string NewContentRating() => $"{ContentRatingPrefix}{LowercaseToken(ContentRatingLength)}";

    public static string NewRatingAuthority() => $"{RatingAuthorityPrefix}{LowercaseToken(RatingAuthorityLength)}";

    public static string NewCoverImageAddress() => $"{HttpsPrefix}{LowercaseToken(CoverImageAddressFirstPartLength)}{ExampleDomainSuffix}/{LowercaseToken(CoverImageAddressSecondPartLength)}{CoverImageAddressSuffix}";

    public static Uri NewCoverImageUri() => new(NewCoverImageAddress(), UriKind.Absolute);

    public static string NewTextShorterThanATitleIdPrefix() => LowercaseToken(Random.Shared.Next(1, TextShorterThanATitleIdPrefixLengthLimit)).ToUpperInvariant();

    public static IReadOnlyList<string> NewDistinctTitleIds(string platformPrefix, int count)
    {
        var firstSerial = Random.Shared.Next(SmallestTitleSerial, LargestTitleSerial - count);
        return [.. Enumerable.Range(0, count).Select(offset => NewTitleIdWithSerial(platformPrefix, firstSerial + offset))];
    }

    public static int NewConceptNumericId() => Random.Shared.Next(1, ConceptNumericIdLimit);

    public static string NewConceptType() => $"{ConceptTypePrefix}{LowercaseToken(ConceptTypeLength)}";

    public static string NewReleaseDateType() => $"{ReleaseDateTypePrefix}{LowercaseToken(ReleaseDateTypeLength)}";

    public static string NewContentRatingDescription() => $"{ContentRatingDescriptionPrefix}{LowercaseToken(ContentRatingDescriptionLength)}";

    public static string NewImageType() => $"{ImageTypePrefix}{LowercaseToken(ImageTypeLength)}";

    public static string NewCompatibilityNoticeType() => $"{CompatibilityNoticeTypePrefix}{LowercaseToken(CompatibilityNoticeTypeLength)}";

    public static string NewNonNumericToken() => $"{NonNumericTokenPrefix}{LowercaseToken(NonNumericTokenLength)}";

    public static int NewMultiplayerPlayerCount() => Random.Shared.Next(SmallestMultiplayerPlayerCount, MultiplayerPlayerCountLimit);

    public static int NewMinimumAge() => Random.Shared.Next(MinimumAgeLimit);

    public static DateTimeOffset NewReleaseTimestamp() =>
        new DateTimeOffset(DateTimeOffset.UtcNow.UtcDateTime.Date, TimeSpan.Zero)
            .AddDays(-Random.Shared.Next(SmallestReleaseTimestamp, ReleaseTimestampLimit));

    public static int NewExpiresInSeconds() => Random.Shared.Next(SmallestExpiresInSeconds, ExpiresInSecondsLimit);

    public static int NewRateLimitMaxRequests() => Random.Shared.Next(SmallestRateLimitMaxRequests, RateLimitMaxRequestsLimit);

    public static double NewRateLimitWindowSeconds() => Random.Shared.Next(SmallestRateLimitWindowSeconds, RateLimitWindowSecondsLimit);

    public static double NewFractionAboveHalf() => SmallestFractionAboveHalf + (Random.Shared.NextDouble() * FractionAboveHalfSpan);

    public static int NewSecondsUntilTheWindowHasRoom() => Random.Shared.Next(SmallestSecondsUntilTheWindowHasRoom, SecondsUntilTheWindowHasRoomLimit);

    public static int NewSecondsAgoInsideAMinuteWindow() => Random.Shared.Next(SmallestSecondsAgoInsideAMinuteWindow, SecondsAgoInsideAMinuteWindowLimit);

    public static int NewSecondsInsideDecember() => Random.Shared.Next(1, (int)TimeSpan.FromDays(DaysInDecember).TotalSeconds + 1);

    public static int NewSmallTokenEstimate() => Random.Shared.Next(1, SmallTokenEstimateLimit);

    public static Guid NewOpenAICallId() => Guid.NewGuid();

    public static double NewExactlyRepresentableSecondsBelow(double limit) =>
        Random.Shared.Next(1, (int)(limit * BinaryFractionsPerSecond)) / BinaryFractionsPerSecond;

    public static TimeSpan NewNonZeroUtcOffset() => TimeSpan.FromHours(Random.Shared.Next(SmallestNonZeroUtcOffset, NonZeroUtcOffsetLimit));

    public static IReadOnlyList<string> NewGenreList(int count) =>
        [.. Enumerable.Range(0, count).Select(_ => NewGenre())];

    public static string NewConceptId() =>
        Random.Shared.Next(SmallestConceptId, ConceptIdLimit).ToString(CultureInfo.InvariantCulture);

    public static string NewConceptIdSortingFirst() =>
        Random.Shared.Next(SmallestConceptIdSortingFirst, ConceptIdSortingFirstLimit).ToString(CultureInfo.InvariantCulture);

    public static string NewConceptIdSortingLast() =>
        Random.Shared.Next(SmallestConceptIdSortingLast, ConceptIdSortingLastLimit).ToString(CultureInfo.InvariantCulture);

    public static string NewOverrideName() => $"{OverrideNamePrefix}{LowercaseToken(OverrideNameLength)}";

    public static string NewEditionKeyword() => $"{LowercaseToken(EditionKeywordFirstPartLength)} {LowercaseToken(EditionKeywordSecondPartLength)}";

    public static int NewEditionRank() => Random.Shared.Next(1, EditionRankLimit);

    public static string NewEntitlementId() => $"{EntitlementIdPrefix}{Guid.NewGuid():N}";

    public static string NewProductId() => $"{ProductIdPrefix}{Guid.NewGuid():N}";

    public static string NewSkuId() => $"{SkuIdPrefix}{Guid.NewGuid():N}";

    public static string NewPackageType() => $"{PackageTypePrefix}{LowercaseToken(PackageTypeLength)}";

    public static string NewGameType() => $"{GameTypePrefix}{LowercaseToken(GameTypeLength)}";

    public static string NewPlatformId() => $"{PlatformIdPrefix}{LowercaseToken(PlatformIdLength)}";

    public static long NewDownloadSizeBytes() => Random.Shared.NextInt64(1, LargestDownloadGibibytes * BytesInGibibyte);

    public static string NewPs3EntitlementId() =>
        $"{RetailPublisherPrefix}{DigitToken(PublisherDigitCount)}-{NewTitleId(Ps3TitleIdPrefix)}-{LowercaseToken(ProductLabelLength).ToUpperInvariant()}";

    public static string NewNonTitleEntitlementId() =>
        $"{InternalPublisherPrefix}{DigitToken(PublisherDigitCount)}-{NewTitleId(NonTitleIdPrefix)}-{LowercaseToken(ProductLabelLength).ToUpperInvariant()}";

    public static string NewEntitlementIdPrefix() => $"{LowercaseToken(EntitlementIdPrefixLength)}-";

    public static string NewJsonPropertyName() => LowercaseToken(JsonPropertyNameLength);

    public static string NewBlankRun() => new(' ', Random.Shared.Next(1, BlankRunLengthLimit));

    public static DateTimeOffset NewNewYearsMidnightAheadOfUtc() =>
        new DateTimeOffset(NewReleaseYear(), 1, 1, 0, 0, 0, NewNonZeroUtcOffset());

    public static string NewNpCommunicationId() => NewTitleId(TrophySetPrefix);

    public static string NewAccessToken() => $"{AccessTokenPrefix}{Guid.NewGuid():N}";

    public static string NewRefreshToken() => $"{RefreshTokenPrefix}{Guid.NewGuid():N}";

    public static string NewNpsso() => $"{NpssoPrefix}{Guid.NewGuid():N}";

    public static string NewAuthorizationCode() => $"{AuthorizationCodePrefix}{Guid.NewGuid():N}";

    public static string NewRequestPath() => $"{RequestPathPrefix}{Guid.NewGuid():N}";

    public static string NewRapidApiKey() => $"{RapidApiKeyPrefix}{Guid.NewGuid():N}";

    public static string NewRawgApiKey() => $"{RawgApiKeyPrefix}{Guid.NewGuid():N}";

    public static string NewOpenAIApiKey() => $"{OpenAIApiKeyPrefix}{Guid.NewGuid():N}";

    public static string NewRedisPassword() => $"{RedisPasswordPrefix}{Guid.NewGuid():N}";

    public static string NewResendApiToken() => $"{ResendApiTokenPrefix}{Guid.NewGuid():N}";

    public static string NewPostgresConnectionString() =>
        new DbConnectionStringBuilder
        {
            [HostKeyword] = NewHostLabel(),
            [DatabaseKeyword] = NewLettersOnlyToken(),
            [UsernameKeyword] = NewLettersOnlyToken(),
            [PasswordKeyword] = NewToken(),
        }.ConnectionString;

    public static Uri NewProviderBaseAddress() =>
        new UriBuilder(Uri.UriSchemeHttps, NewHostLabel()) { Path = "/" }.Uri;

    public static Uri NewProviderBaseAddressUnderAPathPrefix() =>
        new UriBuilder(Uri.UriSchemeHttps, NewHostLabel()) { Path = $"/{LowercaseToken(ProviderBaseAddressUnderAPathPrefixLength)}/" }.Uri;

    public static int NewRetryAfterSeconds() => Random.Shared.Next(SmallestRetryAfterSeconds, RetryAfterSecondsLimit);

    public static int NewEntitlementsBeyondTheLimit() => Random.Shared.Next(1, EntitlementsBeyondTheLimitLimit);

    public static long NewUnexpiredAccessTokenExpiry() =>
        DateTimeOffset.UtcNow.AddSeconds(Random.Shared.Next(SmallestUnexpiredAccessTokenExpiry, UnexpiredAccessTokenExpiryLimit)).ToUnixTimeSeconds();

    public static long NewStoredRefreshTokenExpiry() =>
        DateTimeOffset.UtcNow.AddDays(Random.Shared.Next(SmallestStoredRefreshTokenExpiry, StoredRefreshTokenExpiryLimit)).ToUnixTimeSeconds();

    public static HttpStatusCode NewClientErrorStatusCode() => (HttpStatusCode)Random.Shared.Next(SmallestClientErrorStatusCode, ClientErrorStatusCodeLimit);

    public static HttpStatusCode NewServerErrorStatusCode() => (HttpStatusCode)Random.Shared.Next(SmallestServerErrorStatusCode, ServerErrorStatusCodeLimit);

    public static int NewMultiGenreCount() => Random.Shared.Next(SmallestMultiGenreCount, MultiGenreCountLimit);

    public static string NewPunctuationRun() => new('!', Random.Shared.Next(SmallestPunctuationRunLength, PunctuationRunLengthLimit));

    public static Uri NewUriOnHost(string host) =>
        new UriBuilder(Uri.UriSchemeHttps, host) { Path = NewRequestPath() }.Uri;

    public static string NewUpstreamErrorBody() => $"{UpstreamErrorBodyPrefix}{Guid.NewGuid():N}";

    public static string NewRejectionMessage() => $"{RejectionMessagePrefix}{Guid.NewGuid():N}";

    public static int NewRefreshTokenExpiresInSeconds() => Random.Shared.Next(SmallestRefreshTokenExpiresInSeconds, RefreshTokenExpiresInSecondsLimit);

    public static string NewGameName() => $"{GameNamePrefix}{Guid.NewGuid():N}";

    public static Guid NewIdentitySub() => Guid.NewGuid();

    public static int NewRawgGameId() => Random.Shared.Next(1, RawgGameIdLimit);

    public static double NewOpenCriticScore() => Random.Shared.Next((LargestOpenCriticScore * TenthsPerUnit) + 1) / (double)TenthsPerUnit;

    public static int NewOpenCriticGameId() => Random.Shared.Next(1, OpenCriticGameIdLimit);

    public static double NewCriticScore() => Math.Round(Random.Shared.NextDouble() * LargestPercent, PercentDecimalPlaces);

    public static double NewPercentRecommended() => Math.Round(Random.Shared.NextDouble() * LargestPercent, PercentDecimalPlaces);

    public static double NewStarRating() => Math.Round(Random.Shared.NextDouble() * LargestStarRating, StarRatingDecimalPlaces);

    public static int NewPsnRatingCount() => Random.Shared.Next(1, PsnRatingCountLimit);

    public static string NewGenreDisplayName() => $"{LowercaseToken(GenreDisplayNameFirstPartLength)} {LowercaseToken(GenreDisplayNameSecondPartLength)}";

    public static DateOnly NewReleaseDate() =>
        new DateOnly(EarliestReleaseDateYear, 1, 1).AddDays(Random.Shared.Next(ReleaseDateDaySpan));

    public static int NewReleaseYear() => Random.Shared.Next(SmallestReleaseYear, ReleaseYearLimit);

    public static string NewErrorMessage() => $"{ErrorMessagePrefix}{LowercaseToken(ErrorMessageLength)}";

    public static string NewSettingKey() => $"{SettingKeyPrefix}{Guid.NewGuid():N}";

    public static Guid NewContributorId() => Guid.NewGuid();

    public static string NewFieldName() => $"{FieldNamePrefix}{Guid.NewGuid():N}";

    public static string NewFieldValue() => $"{FieldValuePrefix}{Guid.NewGuid():N}";

    public static int NewPortNumber() => Random.Shared.Next(SmallestUnprivilegedPort, IPEndPoint.MaxPort);

    public static string NewEmailSubject() => $"{EmailSubjectPrefix}{Guid.NewGuid():N}";

    public static string NewHtmlBody() => $"{HtmlBodyPrefix}{Guid.NewGuid():N}{HtmlBodySuffix}";

    public static string NewGroupKey() => $"{GroupKeyPrefix}{Guid.NewGuid():N}";

    public static Guid NewGameId() => Guid.NewGuid();

    public static int NewTrophyProgress() => Random.Shared.Next(1, TrophyProgressLimit);

    public static string NewPublisherPattern() => LowercaseToken(PublisherPatternLength);

    public static string NewChurchName() => $"{ChurchNamePrefix}{LowercaseToken(ChurchNameLength)}";

    public static string NewNonLatinChurchName() =>
        string.Concat(Enumerable.Range(0, NonLatinNameLength).Select(_ => (char)Random.Shared.Next(FirstIdeograph, LastIdeograph)));

    public static string NewStreetName() => $"{Guid.NewGuid():N}{StreetNameSuffix}";

    public static string NewHouseNumber() =>
        Random.Shared.Next(SmallestHouseNumber, HouseNumberLimit).ToString(CultureInfo.InvariantCulture);

    public static string NewImportBlobPath() => $"{Guid.NewGuid():N}/{Guid.NewGuid():N}";

    public static string WithATrailingLetter(string name) => $"{name}{NewPaddingChar()}";

    public static int NewChurchCountSharingABucket() => Random.Shared.Next(SmallestChurchCountSharingABucket, ChurchCountSharingABucketLimit);

    public static double NewOffsetWithinHalfACell() => Random.Shared.Next(1, HundredthsInHalf) / HundredthsPerUnit;

    public static string NewLettersOnlyToken() => LowercaseToken(LettersOnlyTokenLength);

    public static string NewDigitsOnlyToken() => DigitToken(DigitsOnlyTokenLength);

    public static string NewDigitsOnlyName() => DigitToken(DigitsOnlyNameLength);

    public static string DigitToken(int length) =>
        string.Concat(Enumerable.Range(0, length).Select(_ => (char)Random.Shared.Next(FirstDigit, LastDigit + 1)));

    public static string NewCampusName() => $"{CampusNamePrefix}{LowercaseToken(CampusNameLength)}";

    public static string NewFullStateName() => $"{FullStateNamePrefix}{LowercaseToken(FullStateNameLength)}";

    public static string NewNteeCode() =>
        $"{NteeCodePrefix}{Random.Shared.Next(SmallestNteeCode, NteeCodeLimit).ToString(CultureInfo.InvariantCulture)}";

    public static byte NewEarlyWeekDayOfWeek() => (byte)Random.Shared.Next(FirstLateWeekDay);

    public static byte NewLateWeekDayOfWeek() => (byte)Random.Shared.Next(FirstLateWeekDay, DaysInWeek);

    public static byte NewInvalidDayOfWeek() => (byte)Random.Shared.Next(DaysInWeek, byte.MaxValue + 1);

    public static char NewPaddingChar() => (char)Random.Shared.Next(FirstLetter, LastLetter + 1);

    public static int NewOverflowMargin() => Random.Shared.Next(1, OverflowMarginLimit);

    public static decimal NewConfidence() => Math.Round((decimal)Random.Shared.NextDouble(), ConfidenceDecimalPlaces);

    public static int NewWorshipStyleCode() =>
        Random.Shared.Next(ChurchBuilder.MinWorshipStyle, ChurchBuilder.MaxWorshipStyle + 1);

    public static string NewStateCodeText() => NewStateCode().ToString();

    public static string NewOverlongZipDigits() =>
        Random.Shared.NextInt64(SmallestOverlongZipDigits, OverlongZipDigitsLimit)
            .ToString(CultureInfo.InvariantCulture);

    public static string NewParenthesizedPhoneNumber() =>
        $"({Random.Shared.Next(SmallestAreaCode, LargestAreaCode)}) {Random.Shared.Next(SmallestAreaCode, LargestAreaCode)}-{Random.Shared.Next(SmallestLineNumber, LargestLineNumber)}";

    public static string NewProseWithoutJson() => $"{ProseWithoutJsonPrefix}{LowercaseToken(ProseWithoutJsonFirstPartLength)} {LowercaseToken(ProseWithoutJsonSecondPartLength)}";

    public static string NewProseWithoutAPhoneNumber() =>
        $"{LowercaseToken(ProseWithoutAPhoneNumberFirstPartLength)} {LowercaseToken(ProseWithoutAPhoneNumberSecondPartLength)} {LowercaseToken(ProseWithoutAPhoneNumberThirdPartLength)}";

    public static string NewBlobPath() => $"{LowercaseToken(BlobPathFirstPartLength)}/{LowercaseToken(BlobPathSecondPartLength)}{BlobPathSuffix}";

    public static string NewHost() => $"{HostPrefix}{LowercaseToken(HostLength)}{ExampleDomainSuffix}";

    public static string NewMinistryName() => $"{MinistryNamePrefix}{LowercaseToken(MinistryNameLength)}";

    public static string NewMinistryDescription() => $"{MinistryDescriptionPrefix}{LowercaseToken(MinistryDescriptionLength)}";

    public static string NewChurchServiceDescription() => $"{ChurchServiceDescriptionPrefix}{LowercaseToken(ChurchServiceDescriptionLength)}";

    public static string NewDenominationName() => $"{DenominationNamePrefix}{LowercaseToken(DenominationNameLength)}";

    public static string NewLanguageName() => $"{LanguageNamePrefix}{LowercaseToken(LanguageNameLength)}";

    public static string NewServiceTime() =>
        $"{Random.Shared.Next(HoursInDay):D2}:{Random.Shared.Next(MinutesInHour):D2}";

    public static decimal NewGeocodedLatitude() =>
        Math.Round(((decimal)Random.Shared.NextDouble() * GeocodedLatitudeSpan) + 1m, GeocodedDecimalPlaces);

    public static decimal NewGeocodedLongitude() =>
        -Math.Round(((decimal)Random.Shared.NextDouble() * GeocodedLongitudeSpan) + 1m, GeocodedDecimalPlaces);

    public static double NewScoredLatitude() => Math.Round((Random.Shared.NextDouble() * GeocodedLatitudeSpan) + 1, GeocodedDecimalPlaces);

    public static double NewScoredLongitude() => -Math.Round((Random.Shared.NextDouble() * GeocodedLongitudeSpan) + 1, GeocodedDecimalPlaces);

    public static Guid NewCrawlSourceId() => Guid.NewGuid();

    public static decimal NewOutOfRangeLatitude() => Random.Shared.Next(SmallestOutOfRangeLatitude, OutOfRangeLatitudeLimit);

    public static int NewOutOfRangeWorshipStyle() =>
        ChurchBuilder.MaxWorshipStyle + Random.Shared.Next(SmallestUndefinedOffset, LargestUndefinedOffset);

    public static TimeSpan NewJobTimeBudgetAllowance() => TimeSpan.FromSeconds(Random.Shared.Next(SmallestJobTimeBudgetAllowance, JobTimeBudgetAllowanceLimit));

    public static int NewJobRunSeq() => Random.Shared.Next(JobRunSeqLimit);

    public static int NewBatchLimitAboveAFewCandidates() => Random.Shared.Next(SmallestBatchLimitAboveAFewCandidates, BatchLimitAboveAFewCandidatesLimit);

    public static int NewPreviousSitemapChunkCount() => Random.Shared.Next(SmallestPreviousSitemapChunkCount, PreviousSitemapChunkCountLimit);

    public static string NewRawgReleasedText() =>
        NewReleaseDate().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static double NewMetacriticScore() => Random.Shared.Next(1, MetacriticScoreLimit);

    public static int NewRawgPlatformId() => Random.Shared.Next(1, RawgPlatformIdLimit);

    public static string NewRawgPlatformName() => $"{RawgPlatformNamePrefix}{Guid.NewGuid():N}";

    public static string NewEsrbRatingName() => $"{EsrbRatingNamePrefix}{Guid.NewGuid():N}";

    public static string NewProviderErrorBody() => JsonSerializer.Serialize(new { detail = NewErrorMessage() });

    public static string NewOpenCriticRawPayload() => JsonSerializer.Serialize(new { id = NewOpenCriticGameId() });

    public static string NewUnknownSslModeSpelling() => $"{UnknownSslModeSpellingPrefix}{Guid.NewGuid():N}";

    public static string NewPostgresIdentifier() => $"{PostgresIdentifierPrefix}{Guid.NewGuid():N}";

    public static byte[] NewCiphertext() => Guid.NewGuid().ToByteArray();

    public static long NewAccessTokenExpiry() => EarliestAccessTokenExpiry + Random.Shared.Next(1, TokenExpirySpanSeconds);

    public static long NewRefreshTokenExpiry() => EarliestRefreshTokenExpiry + Random.Shared.Next(1, TokenExpirySpanSeconds);

    public static int NewReGeocodeBatchSize() => Random.Shared.Next(SmallestReGeocodeBatchSize, ReGeocodeBatchSizeLimit);

    public static Guid NewRunId() => Guid.NewGuid();

    public static int NewConsecutiveFailureCount() => Random.Shared.Next(SmallestConsecutiveFailureCount, ConsecutiveFailureCountLimit);

    public static string NewHtmlDocument() => $"{HtmlDocumentPrefix}{Guid.NewGuid():N}{HtmlDocumentSuffix}";

    public static string NewPlaintextSecret() => $"{PlaintextSecretPrefix}{Guid.NewGuid():N}";

    public static string NewMalformedJson() => $"{{{LowercaseToken(MalformedJsonLength)}";

    public static TimeSpan NewHeartbeatInterval() => TimeSpan.FromSeconds(Random.Shared.Next(SmallestHeartbeatInterval, HeartbeatIntervalLimit));

    public static Guid NewPublisherTierRuleId() => Guid.NewGuid();

    public static Guid NewFranchiseRuleId() => Guid.NewGuid();

    public static Guid NewEntitlementPullId() => Guid.NewGuid();

    public static Guid NewCampusId() => Guid.NewGuid();

    public static TimeSpan NewScheduleDriftBeyondTolerance() => TimeSpan.FromMinutes(Random.Shared.Next(SmallestScheduleDriftBeyondTolerance, ScheduleDriftBeyondToleranceLimit));

    public static string PunctuationToken(int length) =>
        string.Concat(Enumerable.Range(0, length).Select(_ => Punctuation[Random.Shared.Next(Punctuation.Length)]));

    public static string NewKeyword() => LowercaseToken(Random.Shared.Next(SmallestKeywordLength, KeywordLengthLimit));

    public static string NewPunctuationToken() => PunctuationToken(Random.Shared.Next(1, PunctuationTokenLengthLimit));

    public static string NewPunctuationOnlyQuery() =>
        $"{NewPunctuationToken()} {NewPunctuationToken()}";

    public static string NewUnrecognizedStateCode()
    {
        string candidate;
        do
        {
            candidate = string.Concat(
                Enumerable.Range(0, UspsStateCodeLength).Select(_ => (char)Random.Shared.Next(FirstUppercaseLetter, LastUppercaseLetter + 1)));
        }
        while (StateCodes.TryParse(candidate, out _));

        return candidate;
    }

    public static Uri NewWebsiteUri() => new Uri(NewWebsite());

    public static StateCode NewStateCode()
    {
        var defined = Enum.GetValues<StateCode>();
        return defined[Random.Shared.Next(defined.Length)];
    }

    public static string NewNonGuidSubject() => $"{NonGuidSubjectPrefix}{LowercaseToken(NonGuidSubjectLength)}";

    public static double NewRadiusMiles() => Math.Round(Random.Shared.NextDouble() * LargestRadiusMiles, RadiusDecimalPlaces);

    public static double NewLatitudeBeyondThePole() => LargestLatitude + Math.Round(Random.Shared.NextDouble() * LargestLatitude, CoordinateDecimalPlaces) + 1;

    public static int NewRowCount() => Random.Shared.Next(1, RowCountLimit);

    public static int NewPage() => Random.Shared.Next(1, PageLimit);

    public static int NewPageSize() => Random.Shared.Next(1, PageSizeLimit);

    public static TimeOnly NewTimeOfDayBeforeTheLastHour() => new TimeOnly(Random.Shared.Next(HoursInDay - 1), Random.Shared.Next(MinutesInHour));

    public static decimal NewConfidenceScore() => Math.Round((decimal)Random.Shared.NextDouble(), ChurchBuilder.ConfidenceScoreScale);

    public static string NewNonUspsLetterPair()
    {
        var defined = Enum.GetNames<StateCode>();
        string pair;
        do
        {
            pair = $"{(char)Random.Shared.Next(FirstUppercaseLetter, LastUppercaseLetter + 1)}{(char)Random.Shared.Next(FirstUppercaseLetter, LastUppercaseLetter + 1)}";
        }
        while (defined.Contains(pair, StringComparer.OrdinalIgnoreCase));

        return pair;
    }

    public static string NewAttributeKey() => LowercaseToken(AttributeKeyLength);

    public static string NewAttributeSource() => LowercaseToken(AttributeSourceLength);

    public static decimal NewOutOfRangeOffset() => Random.Shared.Next(1, LargestOffsetSteps + 1) / OffsetStepsPerUnit;

    public static string NewUserName() => LowercaseToken(UserNameLength);

    public static string NewTaggedEmailAddress() =>
        $"{LowercaseToken(TaggedEmailAddressFirstPartLength)}+{LowercaseToken(TaggedEmailAddressSecondPartLength)}@{LowercaseToken(TaggedEmailAddressThirdPartLength)}{ExampleDomainSuffix}";

    public static string NewNonAsciiEmailAddress() =>
        $"{LowercaseToken(NonAsciiEmailAddressFirstPartLength)}ä{LowercaseToken(NonAsciiEmailAddressSecondPartLength)}@{LowercaseToken(NonAsciiEmailAddressThirdPartLength)}{ExampleDomainSuffix}";

    public static string NewProviderKey() => LowercaseToken(ProviderKeyLength);

    public static string NewClaimType() => LowercaseToken(ClaimTypeLength);

    public static string NewRoleName() => LowercaseToken(RoleNameLength);

    public static string NewGivenName() =>
        $"{(char)Random.Shared.Next(FirstUppercaseLetter, LastUppercaseLetter + 1)}{LowercaseToken(GivenNameLength)}";

    public static int NewEntityId() => Random.Shared.Next(1, EntityIdLimit);

    public static string NewRequestId() => LowercaseToken(RequestIdLength);

    public static string NewClientIdentifier() => $"{ClientIdentifierPrefix}{LowercaseToken(ClientIdentifierLength)}";

    public static string NewClientName() => $"{LowercaseToken(ClientNameFirstPartLength)} {LowercaseToken(ClientNameSecondPartLength)}";

    public static string NewApiResourceName() => $"{ApiResourceNamePrefix}{LowercaseToken(ApiResourceNameLength)}";

    public static string NewScopeName() => $"{ScopeNamePrefix}{LowercaseToken(ScopeNameLength)}";

    public static string NewApiScopeName() => $"{NewApiResourceName()}.{LowercaseToken(ApiScopeNameLength)}";

    public static string NewPropertyKey() => LowercaseToken(PropertyKeyLength);

    public static string NewGrantType() => LowercaseToken(GrantTypeLength);

    public static string NewExternalHost() => $"{LowercaseToken(ExternalHostLength)}{ExampleDomainSuffix}";

    public static string NewOrigin() => Uri.UriSchemeHttps + Uri.SchemeDelimiter + NewExternalHost();

    public static string NewCallbackAddress() => $"{NewOrigin()}/{LowercaseToken(CallbackAddressLength)}";

    public static string NewSchemeName() => LowercaseToken(SchemeNameLength);

    public static string NewNamespacedEntityId() => $"{NamespacedEntityIdPrefix}{LowercaseToken(NamespacedEntityIdFirstPartLength)}:{LowercaseToken(NamespacedEntityIdSecondPartLength)}";

    public static string NewSessionKey() => Guid.NewGuid().ToString("N");

    public static string NewSubjectId() => Guid.NewGuid().ToString();

    public static string NewNumericSubjectId() =>
        string.Concat(Enumerable.Range(0, NumericSubjectDigitCount).Select(_ => (char)Random.Shared.Next(FirstDigit, LastDigit + 1)));

    public static string NewLocalPath() => '/' + LowercaseToken(LocalPathLength);

    public static string NewEmailConfirmationToken() => Guid.NewGuid().ToString("N");

    public static string NewModelStateKey() => LowercaseToken(ModelStateKeyLength);

    public static int NewRecoveryCodeCount() => Random.Shared.Next(1, RecoveryCodeCountLimit);

    public static string NewValidationMessage() => $"{LowercaseToken(ValidationMessageFirstPartLength)} {LowercaseToken(ValidationMessageSecondPartLength)}";

    public static string NewFirstAlphabeticalName() => NewTokenFromFirstHalfOfAlphabet(FirstAlphabeticalNameLength);

    public static string NewLastAlphabeticalName() => NewTokenFromSecondHalfOfAlphabet(LastAlphabeticalNameLength);

    public static string NewActivitySourceName() => $"{LowercaseToken(ActivitySourceNameFirstPartLength)}.{LowercaseToken(ActivitySourceNameSecondPartLength)}";

    public static string NewActivityName() => $"{LowercaseToken(ActivityNameFirstPartLength)}-{LowercaseToken(ActivityNameSecondPartLength)}";

    public static string NewKeyId() => Guid.NewGuid().ToString("N");

    public static string NewSigningAlgorithmName() => $"{RsaAlgorithmPrefix}{Random.Shared.Next(SmallestDigestBits, LargestDigestBits + 1)}";

    public static string NewLogoutId() => Guid.NewGuid().ToString("N");

    public static string NewReferenceValueHash() => Guid.NewGuid().ToString("N");

    public static string NewPasswordHash()
    {
        var hash = NewByteSequence(IdentityV3HashLength);
        hash[0] = IdentityV3HashFormatMarker;
        return Convert.ToBase64String(hash);
    }

    public static byte[] NewByteSequence(int length)
    {
        var bytes = new byte[length];
        Random.Shared.NextBytes(bytes);
        return bytes;
    }

    public static byte[] NewIPv4AddressBytes() => NewByteSequence(IPv4AddressBytesLength);

    public static byte[] NewCredentialIdBytes() => NewByteSequence(CredentialIdBytesLength);

    public static byte[] NewPublicKeyBytes() => NewByteSequence(PublicKeyBytesLength);

    public static byte[] NewAttestationObjectBytes() => NewByteSequence(AttestationObjectBytesLength);

    public static byte[] NewClientDataJsonBytes() => NewByteSequence(ClientDataJsonBytesLength);

    public static string NewTenantName() => LowercaseToken(TenantNameLength);

    public static string NewButtonValue() => LowercaseToken(ButtonValueLength);

    public static string NewPasskeyAction() => LowercaseToken(PasskeyActionLength);

    public static string NewAttributeName() => LowercaseToken(AttributeNameLength);

    public static string NewAttributeValue() => LowercaseToken(AttributeValueLength);

    public static string NewButtonLabel() => LowercaseToken(ButtonLabelLength);

    public static string NewPolicyDirectiveSource() => LowercaseToken(PolicyDirectiveSourceLength);

    public static string NewOverlongDisplayName() => LowercaseToken(OverlongDisplayNameLength);

    public static string NewRecoveryCode() => Guid.NewGuid().ToString("N");

    public static string NewAuthenticatorKey() => Guid.NewGuid().ToString("N").ToUpperInvariant();

    public static string NewVerificationCode() =>
        Random.Shared.Next(VerificationCodeLimit).ToString("D6", CultureInfo.InvariantCulture);

    public static string NewPageName() => NewTokenFromFirstHalfOfAlphabet(PageNameLength);

    public static string NewDifferentPageName() => NewTokenFromSecondHalfOfAlphabet(DifferentPageNameLength);

    public static string NewPathSegment() => LowercaseToken(PathSegmentLength);

    public static string NewAdminSectionPage() => $"/{NewPathSegment()}/{NewPageName()}/{NewPathSegment()}";

    public static string NewPunctuatedPageName() =>
        LowercaseToken(PunctuatedPageNameLength) + string.Concat(Enumerable.Range(0, PagePunctuationLength).Select(_ => (char)Random.Shared.Next(FirstPagePunctuation, LastPagePunctuation)));

    public static string NewOverlongPageName() =>
        new((char)Random.Shared.Next(FirstLetter, LastLetter + 1), Random.Shared.Next(SmallestOverlongPageNameLength, OverlongPageNameLengthLimit));

    public static string NewWhitespaceValue() => new(' ', Random.Shared.Next(1, WhitespaceValueLengthLimit));

    public static string WithFormattingSeparators(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var firstBreak = Random.Shared.Next(1, value.Length);
        var secondBreak = Random.Shared.Next(firstBreak, value.Length);
        return string.Concat(value[..firstBreak], ' ', value[firstBreak..secondBreak], '-', value[secondBreak..]);
    }

    public static string WithEmbeddedWhitespace(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Insert(Random.Shared.Next(1, value.Length), NewWhitespaceValue());
    }

    public static string NewTokenFromCodePointRange(int firstCodePoint, int lastCodePoint) =>
        string.Concat(Enumerable
            .Range(0, Random.Shared.Next(SmallestCodePointRunLength, LargestCodePointRunLength))
            .Select(_ => char.ConvertFromUtf32(Random.Shared.Next(firstCodePoint, lastCodePoint + 1))));

    public static string NewOverlongValue() =>
        new((char)Random.Shared.Next(FirstLetter, LastLetter + 1), Random.Shared.Next(SmallestOverlongValueLength, OverlongValueLengthLimit));

    public static string NewControlAndSymbolValue() =>
        NewPunctuatedPageName() + '\0' + '\n' + '\t' + '☃';

    public static DateTimeOffset NewUtcInstant() =>
        DateTimeOffset.UtcNow.AddMinutes(-Random.Shared.Next(SmallestUtcInstant, UtcInstantLimit));

    public static DateTime NewUtcDateTime() => NewUtcInstant().UtcDateTime;

    public static DateTimeOffset NewUtcInstantBefore(DateTimeOffset instant) =>
        instant.AddMinutes(-Random.Shared.Next(SmallestUtcInstantBefore, UtcInstantBeforeLimit));

    public static string NewBrowserUserAgent() => $"{BrowserUserAgentPrefix}{LowercaseToken(BrowserUserAgentFirstPartLength)}) {LowercaseToken(BrowserUserAgentSecondPartLength)}{BrowserUserAgentSuffix}";

    public static string NewPasskeyOptionsJson() => JsonSerializer.Serialize(new { challenge = NewSessionKey() });

    public static string NewPasskeyCredentialJson() =>
        JsonSerializer.Serialize(new { id = LowercaseToken(PasskeyCredentialIdLength), type = PublicKeyCredentialType });

    public static string NewRecaptchaToken() => LowercaseToken(RecaptchaTokenLength);

    public static string NewRecaptchaSecretKey() => LowercaseToken(RecaptchaSecretKeyLength);

    public static string NewRecaptchaSiteKey() => LowercaseToken(RecaptchaSiteKeyLength);

    public static string NewTitle() => Guid.NewGuid().ToString();

    public static string NewTitle(string prefix) => $"{prefix} {Guid.NewGuid():N}";

    public static string NewCanonicalTitle() => NewTitle(LowercaseToken(CanonicalTitleLength).ToUpperInvariant());

    public static string NewCanonicalTitleContaining(string keyword) =>
        NewTitle($"{LowercaseToken(CanonicalTitleContainingLength).ToUpperInvariant()} {keyword}");

    public static string NewPs3TitleId() =>
        NewTitleId(Ps3TitleIdPrefix);

    public static string NewOwnedEdition() => $"{OwnedEditionPrefix}{LowercaseToken(OwnedEditionLength)}";

    public static string NewFranchiseKeyword() => Guid.NewGuid().ToString("N");

    public static int NewJobSeq() => Random.Shared.Next(1, JobSeqLimit);

    public static TimeSpan NewLiveLease() => TimeSpan.FromMinutes(Random.Shared.Next(SmallestLiveLease, LiveLeaseLimit));

    public static DateTimeOffset NewUtcTimestampAtSecondPrecision() =>
        new DateTimeOffset(DateTimeOffset.UtcNow.UtcDateTime.Date, TimeSpan.Zero)
            .AddDays(-Random.Shared.Next(SmallestUtcTimestampAtSecondPrecision, UtcTimestampAtSecondPrecisionLimit))
            .AddSeconds(Random.Shared.Next((int)TimeSpan.SecondsPerDay));

    public static decimal NewStoredCriticScore() => decimal.Round((decimal)Random.Shared.NextDouble() * LargestStoredPercent, PercentDecimalPlaces);

    public static decimal NewStoredPercentRecommended() => decimal.Round((decimal)Random.Shared.NextDouble() * LargestStoredPercent, PercentDecimalPlaces);

    public static string NewTransportFailureMessage() => $"{TransportFailureMessagePrefix}{LowercaseToken(TransportFailureMessageLength)}";

    public static string NewMonitoredServiceDescription() => $"{MonitoredServiceDescriptionPrefix}{LowercaseToken(MonitoredServiceDescriptionLength)}";

    public static string NewServiceAddress() => $"{HttpsPrefix}{LowercaseToken(ServiceAddressLength)}{ExampleDomainSuffix}";

    public static string NewUnexpectedHealthBody() => LowercaseToken(UnexpectedHealthBodyLength);

    public static string NewHostname() => $"{LowercaseToken(HostnameLength)}{ExampleDomainSuffix}";

    public static string NewListeningAddress(string scheme) =>
        $"{scheme}{Uri.SchemeDelimiter}{NewHostname()}:{Random.Shared.Next(SmallestUnprivilegedPort, IPEndPoint.MaxPort + 1)}";

    public static Microsoft.AspNetCore.Http.PathString NewCallbackPath() => new($"/{LowercaseToken(CallbackPathLength)}");

    public static TimeSpan NewPingInterval() => TimeSpan.FromSeconds(Random.Shared.Next(SmallestPingInterval, PingIntervalLimit));

    public static string NewMonitoredServiceName() => $"{LowercaseToken(MonitoredServiceNameFirstPartLength)} {LowercaseToken(MonitoredServiceNameSecondPartLength)}";

    public static string NewDatabaseName() => LowercaseToken(DatabaseNameLength);

    public static string NewSqlLogin() => LowercaseToken(SqlLoginLength);

    public static int NewClosedLoopbackPort()
    {
        using var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        return port;
    }

    public static string NewChatTitle() => $"{LowercaseToken(ChatTitleFirstPartLength)} {LowercaseToken(ChatTitleSecondPartLength)}";

    public static string NewModelName() => $"{LowercaseToken(ModelNameFirstPartLength)}-{LowercaseToken(ModelNameSecondPartLength)}";

    public static string NewMaxOutputTokenCount() =>
        Random.Shared.Next(SmallestMaxOutputTokenCount, MaxOutputTokenCountLimit).ToString(CultureInfo.InvariantCulture);

    public static string NewInstructions() => $"{LowercaseToken(InstructionsFirstPartLength)} {LowercaseToken(InstructionsSecondPartLength)}";

    public static double NewSortedSetScore() => Random.Shared.Next(1, SortedSetScoreLimit);

    public static long NewRedisListLength() => Random.Shared.Next(1, RedisListLengthLimit);

    public static string NewResponseId() => $"{ResponseIdPrefix}{LowercaseToken(ResponseIdLength)}";

    public static string NewNonGuidSortedSetMember() => LowercaseToken(NonGuidSortedSetMemberLength);

    public static string NewUnparseableTimestamp() => LowercaseToken(UnparseableTimestampLength);

    public static string NewMessageText() => $"{LowercaseToken(MessageTextFirstPartLength)} {LowercaseToken(MessageTextSecondPartLength)}";

    public static int NewLatencyMilliseconds() => Random.Shared.Next(1, LatencyMillisecondsLimit);

    public static string NewRequestActivityName() => $"{RequestActivityNamePrefix}{LowercaseToken(RequestActivityNameLength)}";

    public static string NewWorkActivityName() => $"{LowercaseToken(WorkActivityNameFirstPartLength)}.{LowercaseToken(WorkActivityNameSecondPartLength)}.{LowercaseToken(WorkActivityNameThirdPartLength)}";

    public static long NewUnixSeconds() =>
        DateTimeOffset.UtcNow.AddSeconds(-Random.Shared.Next(SmallestUnixSeconds, UnixSecondsLimit)).ToUnixTimeSeconds();

    public static string NewProductModel() =>
        $"{LowercaseToken(ProductModelPrefixLength).ToUpperInvariant()}{Random.Shared.Next(SmallestProductModelNumber, LargestProductModelNumber)}{NewLowercaseLetter().ToUpperInvariant()}";

    public static string NewOpenApiDocumentName() => LowercaseToken(OpenApiDocumentNameLength);

    public static string NewRoutePrefix() => LowercaseToken(RoutePrefixLength);

    public static string NewEntitySetName() => LowercaseToken(EntitySetNameLength);

    public static string NewMalformedGuid() => $"{LowercaseToken(MalformedGuidFirstPartLength)}-{LowercaseToken(MalformedGuidSecondPartLength)}";

    public static string NewUppercaseMarker() => LowercaseToken(UppercaseMarkerLength).ToUpperInvariant();

    public static string NewTimeoutMessage() => $"{TimeoutMessagePrefix}{LowercaseToken(TimeoutMessageLength)}";

    public static string NewUppercaseSortingName() => $"{UppercaseSortingNamePrefix}{NewProductName()}";

    public static string NewLowercaseSortingName() => $"{LowercaseSortingNamePrefix}{NewProductName()}";

    public static string NewSettingToken() => Guid.NewGuid().ToString("N");

    public static int NewEventIdentifier() => Random.Shared.Next();

    public static T NewDefinedValue<T>()
        where T : struct, Enum
    {
        var defined = Enum.GetValues<T>();
        return defined[Random.Shared.Next(defined.Length)];
    }

    public static T NewUndefinedValue<T>()
        where T : struct, Enum
    {
        var largest = Enum.GetValues<T>().Max(value => Convert.ToInt32(value, CultureInfo.InvariantCulture));
        return (T)Enum.ToObject(typeof(T), largest + Random.Shared.Next(SmallestUndefinedOffset, LargestUndefinedOffset));
    }

    public static string NewTokenOtherThan(params string[] excluded)
    {
        ArgumentNullException.ThrowIfNull(excluded);
        string candidate;
        do
        {
            candidate = LowercaseToken(Random.Shared.Next(SmallestOtherTokenLength, LargestOtherTokenLength));
        }
        while (excluded.Contains(candidate, StringComparer.Ordinal));

        return candidate;
    }

    public static TimeSpan NewDurationShorterThan(TimeSpan ceiling) =>
        TimeSpan.FromSeconds(Random.Shared.Next(1, (int)ceiling.TotalSeconds));

    public static string NewTitleId(string platformPrefix) =>
        NewTitleIdWithSerial(platformPrefix, Random.Shared.Next(SmallestTitleSerial, LargestTitleSerial));

    public static string NewTitleIdWithSerial(string platformPrefix, int serial) => $"{platformPrefix}{serial}{TitleIdSuffix}";

    public static string NewStoreProductId(string platformPrefix) =>
        $"{RetailPublisherPrefix}{DigitToken(PublisherDigitCount)}-{NewTitleId(platformPrefix)}-{LowercaseToken(ProductLabelLength).ToUpperInvariant()}";

    public static byte[] NewRandomBytes(int length)
    {
        var bytes = new byte[length];
        RandomNumberGenerator.Fill(bytes);
        return bytes;
    }

    public static int NewPageAlignedCursor(int pageSize) => Random.Shared.Next(1, LargestPageMultiple) * pageSize;

    public static Uri NewHttpsUri(string host, string? path = null) =>
        new UriBuilder(Uri.UriSchemeHttps, host) { Path = path ?? NewRequestPath() }.Uri;

    public static Uri NewHttpUri(string host) => new UriBuilder(Uri.UriSchemeHttp, host) { Path = NewRequestPath() }.Uri;

    public static Uri NewUriWithTraversal(string host) =>
        new UriBuilder(Uri.UriSchemeHttps, host) { Path = $"{NewRequestPath()}/../../{NewRequestPath()}" }.Uri;

    public static Uri NewUriWithRawSegment(string host, string rawSegment) =>
        new Uri($"{Uri.UriSchemeHttps}://{host}/{NewRequestPath()}/{rawSegment}/{NewRequestPath()}");

    public static decimal NewScoreAtOrAbove(decimal threshold) =>
        threshold + (Random.Shared.Next(0, LargestScoreStepAbove) / (decimal)TenthsPerUnit);

    public static decimal NewScoreBelow(decimal threshold) =>
        threshold - (Random.Shared.Next(1, LargestScoreStepBelow) / (decimal)TenthsPerUnit);

    public static string NewUserAgentTaggedWith(string token) => $"{NewBrowserUserAgent()} {token}/{UserAgentTagVersion}";

    public static string NewLetterPair() =>
        $"{(char)Random.Shared.Next(FirstUppercaseLetter, LastUppercaseLetter + 1)}{(char)Random.Shared.Next(FirstUppercaseLetter, LastUppercaseLetter + 1)}";

    public static string NewWebSafeBase64Key(int length) =>
        Convert.ToBase64String(NewRandomBytes(length)).Replace('+', '-').Replace('/', '_');

    public static string NewSingleArgumentFormat() => $"{LowercaseToken(SingleArgumentFormatFirstPartLength)} {{0}} {LowercaseToken(SingleArgumentFormatSecondPartLength)}";

    public static int NewWorshipStyleCodeOtherThanUnknown() =>
        Random.Shared.Next(ChurchBuilder.MinWorshipStyle + 1, ChurchBuilder.MaxWorshipStyle + 1);

    public static DisplayPrice NewDisplayPrice(string currencyPrefix, int centsPerUnit)
    {
        ArgumentNullException.ThrowIfNull(currencyPrefix);
        var fractionDigits = (centsPerUnit - 1).ToString(CultureInfo.InvariantCulture).Length;
        if (centsPerUnit <= 1 || (decimal)Math.Pow(DecimalBase, fractionDigits) != centsPerUnit)
        {
            throw new ArgumentOutOfRangeException(nameof(centsPerUnit), centsPerUnit, CentsPerUnitRefusal);
        }

        var cents = Random.Shared.Next(centsPerUnit, LargestDisplayPriceUnits * centsPerUnit);
        var amount = decimal.Divide(cents, centsPerUnit).ToString($"{FixedPointFormat}{fractionDigits}", CultureInfo.InvariantCulture);
        return new DisplayPrice($"{currencyPrefix}{amount}", cents);
    }
}

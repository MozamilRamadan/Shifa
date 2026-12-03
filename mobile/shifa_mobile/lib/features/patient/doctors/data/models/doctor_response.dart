
class PagedDoctorsResponse {
  final List<DoctorResponse> items;
  final int pageNumber;
  final int pageSize;
  final int totalCount;
  final int totalPages;
  final bool hasPreviousPage;
  final bool hasNextPage;

  const PagedDoctorsResponse({
    required this.items,
    required this.pageNumber,
    required this.pageSize,
    required this.totalCount,
    required this.totalPages,
    required this.hasPreviousPage,
    required this.hasNextPage,
  });

  factory PagedDoctorsResponse.fromJson(
    Map<String, dynamic> json,
  ) {
    return PagedDoctorsResponse(
      items: (json['items'] as List<dynamic>)
          .map(
            (item) => DoctorResponse.fromJson(
              item as Map<String, dynamic>,
            ),
          )
          .toList(),
      pageNumber: json['pageNumber'] as int,
      pageSize: json['pageSize'] as int,
      totalCount: json['totalCount'] as int,
      totalPages: json['totalPages'] as int,
      hasPreviousPage: json['hasPreviousPage'] as bool,
      hasNextPage: json['hasNextPage'] as bool,
    );
  }
}

class DoctorResponse {
  final int doctorId;
  final int userId;
  final String fullName;
  final String specialization;
  final String? qualification;
  final int? yearsOfExperience;
  final String? clinicAddress;

  const DoctorResponse({
    required this.doctorId,
    required this.userId,
    required this.fullName,
    required this.specialization,
    this.qualification,
    this.yearsOfExperience,
    this.clinicAddress,
  });

  factory DoctorResponse.fromJson(
    Map<String, dynamic> json,
  ) {
    return DoctorResponse(
      doctorId: json['doctorId'] as int,
      userId: json['userId'] as int,
      fullName: json['fullName'] as String,
      specialization: json['specialization'] as String,
      qualification: json['qualification'] as String?,
      yearsOfExperience: json['yearsOfExperience'] as int?,
      clinicAddress: json['clinicAddress'] as String?,
    );
  }
}

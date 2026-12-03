import 'approved_patient_response.dart';

class PagedApprovedPatientsResponse {
  final int pageNumber;
  final int pageSize;
  final int totalCount;
  final int totalPages;
  final List<ApprovedPatientResponse> data;

  const PagedApprovedPatientsResponse({
    required this.pageNumber,
    required this.pageSize,
    required this.totalCount,
    required this.totalPages,
    required this.data,
  });

  factory PagedApprovedPatientsResponse.fromJson(Map<String, dynamic> json) {
    return PagedApprovedPatientsResponse(
      pageNumber: json['pageNumber'] as int,
      pageSize: json['pageSize'] as int,
      totalCount: json['totalCount'] as int,
      totalPages: json['totalPages'] as int,
      data: (json['data'] as List<dynamic>)
          .map(
            (item) => ApprovedPatientResponse.fromJson(
              Map<String, dynamic>.from(item as Map),
            ),
          )
          .toList(),
    );
  }
}

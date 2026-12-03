class PagedPermissionsResponse {
  final int pageNumber;
  final int pageSize;
  final int totalCount;
  final int totalPages;
  final List<PermissionResponse> data;

  const PagedPermissionsResponse({
    required this.pageNumber,
    required this.pageSize,
    required this.totalCount,
    required this.totalPages,
    required this.data,
  });

  factory PagedPermissionsResponse.fromJson(
    Map<String, dynamic> json,
  ) {
    return PagedPermissionsResponse(
      pageNumber: json['pageNumber'] as int,
      pageSize: json['pageSize'] as int,
      totalCount: json['totalCount'] as int,
      totalPages: json['totalPages'] as int,
      data: (json['data'] as List<dynamic>)
          .map(
            (item) => PermissionResponse.fromJson(
              item as Map<String, dynamic>,
            ),
          )
          .toList(),
    );
  }
}

class PermissionResponse {
  final int id;
  final int doctorId;
  final String? reason;
  final String status;
  final DateTime createdAt;
  final DateTime? expiresAt;

  const PermissionResponse({
    required this.id,
    required this.doctorId,
    this.reason,
    required this.status,
    required this.createdAt,
    this.expiresAt,
  });

  factory PermissionResponse.fromJson(
    Map<String, dynamic> json,
  ) {
    return PermissionResponse(
      id: json['id'] as int,
      doctorId: json['doctorId'] as int,
      reason: json['reason'] as String?,
      status: json['status'] as String,
      createdAt: DateTime.parse(json['createdAt'] as String),
      expiresAt: json['expiresAt'] == null
          ? null
          : DateTime.parse(json['expiresAt'] as String),
    );
  }
}
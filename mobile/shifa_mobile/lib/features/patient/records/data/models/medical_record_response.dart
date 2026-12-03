class PagedMedicalRecordsResponse {
  final int pageNumber;
  final int pageSize;
  final int totalCount;
  final int totalPages;
  final List<MedicalRecordResponse> data;

  const PagedMedicalRecordsResponse({
    required this.pageNumber,
    required this.pageSize,
    required this.totalCount,
    required this.totalPages,
    required this.data,
  });

  factory PagedMedicalRecordsResponse.fromJson(Map<String, dynamic> json) {
    return PagedMedicalRecordsResponse(
      pageNumber: json['pageNumber'] as int,
      pageSize: json['pageSize'] as int,
      totalCount: json['totalCount'] as int,
      totalPages: json['totalPages'] as int,
      data: (json['data'] as List<dynamic>)
          .map(
            (item) =>
                MedicalRecordResponse.fromJson(item as Map<String, dynamic>),
          )
          .toList(),
    );
  }
}

class MedicalRecordResponse {
  final int id;
  final String title;
  final String diagnosis;
  final String? description;
  final String? treatment;
  final String? prescription;
  final DateTime recordDate;
  final String doctorName;
  final List<MedicalRecordFileResponse> files;

  const MedicalRecordResponse({
    required this.id,
    required this.title,
    required this.diagnosis,
    this.description,
    this.treatment,
    this.prescription,
    required this.recordDate,
    required this.doctorName,
    required this.files,
  });

  factory MedicalRecordResponse.fromJson(Map<String, dynamic> json) {
    return MedicalRecordResponse(
      id: json['id'] as int,
      title: json['title'] as String,
      diagnosis: json['diagnosis'] as String,
      description: json['description'] as String?,
      treatment: json['treatment'] as String?,
      prescription: json['prescription'] as String?,
      recordDate: DateTime.parse(json['recordDate'] as String),
      doctorName: json['doctorName'] as String,
      files: (json['files'] as List<dynamic>)
          .map(
            (item) => MedicalRecordFileResponse.fromJson(
              item as Map<String, dynamic>,
            ),
          )
          .toList(),
    );
  }
}

class MedicalRecordFileResponse {
  final int id;
  final String fileName;
  final String fileType;
  final int fileSize;
  final DateTime uploadedAt;

  const MedicalRecordFileResponse({
    required this.id,
    required this.fileName,
    required this.fileType,
    required this.fileSize,
    required this.uploadedAt,
  });

  factory MedicalRecordFileResponse.fromJson(Map<String, dynamic> json) {
    return MedicalRecordFileResponse(
      id: json['id'] as int,
      fileName: json['fileName'] as String,
      fileType: json['fileType'] as String,
      fileSize: json['fileSize'] as int,
      uploadedAt: DateTime.parse(json['uploadedAt'] as String),
    );
  }
}

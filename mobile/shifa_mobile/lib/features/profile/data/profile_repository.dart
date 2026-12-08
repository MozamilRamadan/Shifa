import 'package:dio/dio.dart';

class ProfileRepository {
  final Dio _dio;

  ProfileRepository(this._dio);

  Future<Map<String, dynamic>> getMyProfile() async {
    final response = await _dio.get('Users/me');
    return Map<String, dynamic>.from(response.data);
  }

  Future<void> updateMyProfile({
    required String firstName,
    required String lastName,
  }) async {
    await _dio.put(
      'Users/me',
      data: {'firstName': firstName, 'lastName': lastName},
    );
  }

  Future<void> changePassword({
    required String currentPassword,
    required String newPassword,
    required String confirmNewPassword,
  }) async {
    await _dio.put(
      'Users/change-password',
      data: {
        'currentPassword': currentPassword,
        'newPassword': newPassword,
        'confirmNewPassword': confirmNewPassword,
      },
    );
  }

  Future<Map<String, dynamic>> getMyPatientProfile() async {
    final response = await _dio.get('Patients/me');
    return Map<String, dynamic>.from(response.data);
  }

  Future<Map<String, dynamic>> getMyDoctorProfile() async {
    final response = await _dio.get('Doctors/me');
    return Map<String, dynamic>.from(response.data);
  }

  Future<Map<String, dynamic>> createDoctorProfile({
    required String specialization,
    required String licenseNumber,
    String? qualification,
    int? yearsOfExperience,
    String? clinicAddress,
  }) async {
    final response = await _dio.post(
      'Doctors/profile',
      data: {
        'specialization': specialization,
        'licenseNumber': licenseNumber,
        'qualification': qualification,
        'yearsOfExperience': yearsOfExperience,
        'clinicAddress': clinicAddress,
      },
    );

    return Map<String, dynamic>.from(response.data);
  }

  Future<Map<String, dynamic>> updateMyPatientProfile({
    String? dateOfBirth,
    String? gender,
    String? bloodType,
    String? address,
    String? emergencyContactName,
    String? emergencyContactPhone,
  }) async {
    final response = await _dio.put(
      'Patients/me',
      data: {
        'dateOfBirth': dateOfBirth,
        'gender': gender,
        'bloodType': bloodType,
        'address': address,
        'emergencyContactName': emergencyContactName,
        'emergencyContactPhone': emergencyContactPhone,
      },
    );

    return Map<String, dynamic>.from(response.data);
  }

Future<Map<String, dynamic>> updateMyDoctorProfile({
  required String specialization,
  required String licenseNumber,
  String? qualification,
  int? yearsOfExperience,
  String? clinicAddress,
}) async {
  final response = await _dio.put(
    'Doctors/me',
    data: {
      'specialization': specialization,
      'licenseNumber': licenseNumber,
      'qualification': qualification,
      'yearsOfExperience': yearsOfExperience,
      'clinicAddress': clinicAddress,
    },
  );

  return Map<String, dynamic>.from(response.data);
}

}

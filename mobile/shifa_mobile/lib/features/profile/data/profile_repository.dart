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
}

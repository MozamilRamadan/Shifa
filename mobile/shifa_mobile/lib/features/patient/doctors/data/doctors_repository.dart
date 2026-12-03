
import 'package:dio/dio.dart';

import 'models/doctor_response.dart';

class DoctorsRepository {
  final Dio _dio;

  DoctorsRepository(this._dio);

  Future<PagedDoctorsResponse> searchDoctors({
    String? searchTerm,
    String? specialization,
    int pageNumber = 1,
    int pageSize = 10,
  }) async {
    final response = await _dio.get(
      'Doctors',
      queryParameters: {
        if (searchTerm != null && searchTerm.trim().isNotEmpty)
          'searchTerm': searchTerm.trim(),
        if (specialization != null && specialization.trim().isNotEmpty)
          'specialization': specialization.trim(),
        'pageNumber': pageNumber,
        'pageSize': pageSize,
      },
    );

    return PagedDoctorsResponse.fromJson(
      Map<String, dynamic>.from(response.data),
    );
  }
}

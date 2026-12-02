class AuthenticationResponse {
  final int userId;
  final String email;
  final String firstName;
  final String lastName;
  final List<String> roles;
  final String accessToken;
  final DateTime accessTokenExpiresAt;
  final String refreshToken;
  final DateTime refreshTokenExpiresAt;

  const AuthenticationResponse({
    required this.userId,
    required this.email,
    required this.firstName,
    required this.lastName,
    required this.roles,
    required this.accessToken,
    required this.accessTokenExpiresAt,
    required this.refreshToken,
    required this.refreshTokenExpiresAt,
  });

  factory AuthenticationResponse.fromJson(Map<String, dynamic> json) {
    return AuthenticationResponse(
      userId: json['userId'],
      email: json['email'],
      firstName: json['firstName'],
      lastName: json['lastName'],
      roles: List<String>.from(json['roles'] ?? []),
      accessToken: json['accessToken'],
      accessTokenExpiresAt: DateTime.parse(json['accessTokenExpiresAt']),
      refreshToken: json['refreshToken'],
      refreshTokenExpiresAt: DateTime.parse(json['refreshTokenExpiresAt']),
    );
  }
}

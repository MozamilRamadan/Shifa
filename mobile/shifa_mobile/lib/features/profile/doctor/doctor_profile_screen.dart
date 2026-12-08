import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../l10n/app_localizations.dart';
import '../../../core/errors/api_error_handler.dart';
import '../../auth/presentation/auth_controller.dart';
import '../data/profile_providers.dart';

class DoctorProfileScreen extends ConsumerStatefulWidget {
  const DoctorProfileScreen({super.key});

  @override
  ConsumerState<DoctorProfileScreen> createState() =>
      _DoctorProfileScreenState();
}

class _DoctorProfileScreenState extends ConsumerState<DoctorProfileScreen> {
  Map<String, dynamic>? _doctorProfile;
  Map<String, dynamic>? _userProfile;

  bool _loading = true;

  ThemeData get _theme => Theme.of(context);
  ColorScheme get _scheme => _theme.colorScheme;

  Color get _primary => _scheme.primary;
  Color get _secondary => _scheme.secondary;
  Color get _surface => _scheme.surface;
  Color get _text => _scheme.onSurface;
  Color get _muted => _scheme.onSurfaceVariant;

  @override
  void initState() {
    super.initState();
    _loadProfile();
  }

  Future<void> _loadProfile() async {
    setState(() => _loading = true);

    try {
      final repository = ref.read(profileRepositoryProvider);

      final results = await Future.wait([
        repository.getMyDoctorProfile(),
        repository.getMyProfile(),
      ]);

      if (!mounted) return;

      setState(() {
        _doctorProfile = results[0];
        _userProfile = results[1];
      });
    } catch (e) {
      if (!mounted) return;
      _showMessage(ApiErrorHandler.getMessage(e));
    } finally {
      if (mounted) {
        setState(() => _loading = false);
      }
    }
  }

  Future<void> _editProfile() async {
    if (_doctorProfile == null) return;

    final updated = await context.push<bool>(
      '/doctor-edit-profile',
      extra: {
        ..._doctorProfile!,
        'firstName': _userProfile?['firstName'],
        'lastName': _userProfile?['lastName'],
      },
    );

    if (updated == true && mounted) {
      await _loadProfile();
    }
  }

  Future<void> _copyDoctorId() async {
    final doctorId = _doctorProfile?['doctorId'];

    if (doctorId == null) return;

    await Clipboard.setData(ClipboardData(text: doctorId.toString()));

    if (!mounted) return;
    _showMessage('Doctor ID copied');
  }

  Future<void> _logout() async {
    try {
      await ref.read(authControllerProvider.notifier).logout();
    } catch (_) {}

    if (mounted) context.go('/login');
  }

  void _showMessage(String message) {
    ScaffoldMessenger.of(context)
      ..hideCurrentSnackBar()
      ..showSnackBar(SnackBar(content: Text(message)));
  }

  String _displayValue(dynamic value) {
    if (value == null || value.toString().trim().isEmpty) {
      return 'Not provided';
    }

    return value.toString();
  }

  String _applicationStatus(dynamic status) {
    if (status == null) return 'Unknown';

    final value = status.toString().toLowerCase();

    if (value == '1' || value == 'pending') return 'Pending';
    if (value == '2' || value == 'approved') return 'Approved';
    if (value == '3' || value == 'rejected') return 'Rejected';

    return value;
  }

  Color _statusColor(dynamic status) {
    final value = _applicationStatus(status);

    if (value == 'Approved') return Colors.green;
    if (value == 'Rejected') return _scheme.error;

    return _scheme.tertiary;
  }

  Widget _sectionTitle(String title, IconData icon) {
    return Padding(
      padding: const EdgeInsets.only(top: 24, bottom: 12),
      child: Row(
        children: [
          Icon(icon, color: _secondary, size: 21),
          const SizedBox(width: 9),
          Text(
            title,
            style: TextStyle(
              color: _primary,
              fontSize: 16,
              fontWeight: FontWeight.bold,
            ),
          ),
        ],
      ),
    );
  }

  Widget _infoCard(List<Widget> children) {
    return Container(
      width: double.infinity,
      padding: const EdgeInsets.all(18),
      decoration: BoxDecoration(
        color: _surface,
        borderRadius: BorderRadius.circular(18),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: children,
      ),
    );
  }

  Widget _infoItem(String label, dynamic value) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 17),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(label, style: TextStyle(color: _muted, fontSize: 12)),
          const SizedBox(height: 5),
          Text(
            _displayValue(value),
            style: TextStyle(
              color: _text,
              fontSize: 15,
              fontWeight: FontWeight.w600,
            ),
          ),
        ],
      ),
    );
  }

  Widget _actionTile({
    required IconData icon,
    required String title,
    required VoidCallback onTap,
    Color? iconColor,
    bool danger = false,
  }) {
    final effectiveColor = iconColor ?? _secondary;

    return Material(
      color: Colors.transparent,
      borderRadius: BorderRadius.circular(18),
      clipBehavior: Clip.antiAlias,
      child: ListTile(
        contentPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 5),
        leading: Container(
          width: 44,
          height: 44,
          decoration: BoxDecoration(
            color: effectiveColor.withValues(alpha: 0.10),
            borderRadius: BorderRadius.circular(13),
          ),
          child: Icon(icon, color: effectiveColor),
        ),
        title: Text(
          title,
          style: TextStyle(
            color: danger ? _scheme.error : _text,
            fontWeight: FontWeight.w600,
          ),
        ),
        trailing: Icon(Icons.arrow_forward_ios, size: 16, color: _muted),
        onTap: onTap,
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    final doctor = _doctorProfile;
    final user = _userProfile;

    final firstName = user?['firstName']?.toString() ?? '';
    final lastName = user?['lastName']?.toString() ?? '';
    final fullName = '$firstName $lastName'.trim();

    final status = doctor?['applicationStatus'];

    return Scaffold(
      backgroundColor: _theme.scaffoldBackgroundColor,
      appBar: AppBar(
        backgroundColor: _surface,
        elevation: 0,
        title: Text(
          l10n.profile,
          style: TextStyle(color: _primary, fontWeight: FontWeight.bold),
        ),
        actions: [
          IconButton(
            tooltip: l10n.logout,
            onPressed: _logout,
            icon: Icon(Icons.logout_rounded, color: _primary),
          ),
          const SizedBox(width: 8),
        ],
      ),
      body: _loading
          ? Center(child: CircularProgressIndicator(color: _primary))
          : doctor == null
          ? Center(
              child: ElevatedButton(
                onPressed: _loadProfile,
                child: Text(l10n.retry),
              ),
            )
          : SafeArea(
              child: SingleChildScrollView(
                padding: const EdgeInsets.all(20),
                child: Center(
                  child: ConstrainedBox(
                    constraints: const BoxConstraints(maxWidth: 600),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.stretch,
                      children: [
                        // Header
                        Container(
                          padding: const EdgeInsets.all(24),
                          decoration: BoxDecoration(
                            gradient: LinearGradient(
                              colors: [
                                _primary,
                                _primary.withValues(alpha: 0.82),
                              ],
                            ),
                            borderRadius: BorderRadius.circular(22),
                          ),
                          child: Column(
                            children: [
                              CircleAvatar(
                                radius: 43,
                                backgroundColor: _surface,
                                child: Icon(
                                  Icons.medical_services_rounded,
                                  size: 45,
                                  color: _primary,
                                ),
                              ),
                              const SizedBox(height: 14),
                              Text(
                                fullName.isEmpty ? 'Doctor' : fullName,
                                textAlign: TextAlign.center,
                                style: TextStyle(
                                  fontSize: 21,
                                  fontWeight: FontWeight.bold,
                                  color: _scheme.onPrimary,
                                ),
                              ),
                              const SizedBox(height: 5),
                              Text(
                                'Doctor Account',
                                style: TextStyle(
                                  color: _scheme.onPrimary.withValues(
                                    alpha: 0.75,
                                  ),
                                ),
                              ),
                            ],
                          ),
                        ),

                        // Doctor ID
                        const SizedBox(height: 18),
                        _infoCard([
                          Row(
                            children: [
                              Icon(Icons.badge_outlined, color: _secondary),
                              const SizedBox(width: 12),
                              Expanded(
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.start,
                                  children: [
                                    Text(
                                      'Doctor ID',
                                      style: TextStyle(color: _muted),
                                    ),
                                    const SizedBox(height: 4),
                                    SelectableText(
                                      _displayValue(doctor['doctorId']),
                                      style: TextStyle(
                                        color: _primary,
                                        fontSize: 20,
                                        fontWeight: FontWeight.bold,
                                      ),
                                    ),
                                  ],
                                ),
                              ),
                              IconButton(
                                onPressed: _copyDoctorId,
                                tooltip: 'Copy ID',
                                icon: Icon(
                                  Icons.copy_rounded,
                                  color: _secondary,
                                ),
                              ),
                            ],
                          ),
                          const SizedBox(height: 12),
                          Row(
                            children: [
                              Text(
                                'Application Status',
                                style: TextStyle(color: _muted),
                              ),
                              const Spacer(),
                              Container(
                                padding: const EdgeInsets.symmetric(
                                  horizontal: 12,
                                  vertical: 6,
                                ),
                                decoration: BoxDecoration(
                                  color: _statusColor(status)
                                      .withValues(alpha: 0.12),
                                  borderRadius: BorderRadius.circular(20),
                                ),
                                child: Text(
                                  _applicationStatus(status),
                                  style: TextStyle(
                                    color: _statusColor(status),
                                    fontWeight: FontWeight.w600,
                                  ),
                                ),
                              ),
                            ],
                          ),
                        ]),

                        // Personal information
                        _sectionTitle(
                          'Personal Information',
                          Icons.person_outline,
                        ),
                        _infoCard([
                          _infoItem('First Name', firstName),
                          _infoItem('Last Name', lastName),
                          _infoItem('User ID', doctor['userId']),
                        ]),

                        // Professional information
                        _sectionTitle(
                          'Professional Information',
                          Icons.medical_services_outlined,
                        ),
                        _infoCard([
                          _infoItem('Specialization', doctor['specialization']),
                          _infoItem('License Number', doctor['licenseNumber']),
                          _infoItem('Qualification', doctor['qualification']),
                          _infoItem(
                            'Years of Experience',
                            doctor['yearsOfExperience'],
                          ),
                          _infoItem('Clinic Address', doctor['clinicAddress']),
                        ]),

                        const SizedBox(height: 18),

                        // Edit profile
                        SizedBox(
                          height: 50,
                          child: ElevatedButton.icon(
                            onPressed: _editProfile,
                            icon: const Icon(Icons.edit_outlined),
                            label: const Text('Edit Profile'),
                            style: ElevatedButton.styleFrom(
                              backgroundColor: _secondary,
                              foregroundColor: _scheme.onSecondary,
                              shape: RoundedRectangleBorder(
                                borderRadius: BorderRadius.circular(13),
                              ),
                            ),
                          ),
                        ),

                        // Account settings
                        _sectionTitle(
                          'Account Settings',
                          Icons.settings_outlined,
                        ),
                        Container(
                          decoration: BoxDecoration(
                            color: _surface,
                            borderRadius: BorderRadius.circular(18),
                          ),
                          child: _actionTile(
                            icon: Icons.lock_outline,
                            title: l10n.changePassword,
                            onTap: () => context.push('/change-password'),
                          ),
                        ),

                        const SizedBox(height: 24),

                        Container(
                          decoration: BoxDecoration(
                            color: _surface,
                            borderRadius: BorderRadius.circular(18),
                          ),
                          child: _actionTile(
                            icon: Icons.logout_rounded,
                            title: l10n.logout,
                            iconColor: _scheme.error,
                            danger: true,
                            onTap: _logout,
                          ),
                        ),

                        const SizedBox(height: 30),
                        Center(
                          child: Text(
                            'Shifa • Smart Healthcare',
                            style: TextStyle(color: _muted, fontSize: 12),
                          ),
                        ),
                      ],
                    ),
                  ),
                ),
              ),
            ),
    );
  }
}

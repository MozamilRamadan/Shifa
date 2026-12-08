
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../l10n/app_localizations.dart';
import '../../../core/errors/api_error_handler.dart';
import '../../auth/presentation/auth_controller.dart';
import '../data/profile_providers.dart';

class PatientProfileScreen extends ConsumerStatefulWidget {
  const PatientProfileScreen({super.key});

  @override
  ConsumerState<PatientProfileScreen> createState() =>
      _PatientProfileScreenState();
}

class _PatientProfileScreenState
    extends ConsumerState<PatientProfileScreen> {
  Map<String, dynamic>? _patientProfile;
  Map<String, dynamic>? _userProfile;

  bool _loading = true;

  ThemeData get _theme => Theme.of(context);
  ColorScheme get _scheme => _theme.colorScheme;

  Color get _primary => _scheme.primary;
  Color get _secondary => _scheme.secondary;
  Color get _background => _theme.scaffoldBackgroundColor;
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
        repository.getMyPatientProfile(),
        repository.getMyProfile(),
      ]);

      if (!mounted) return;

      setState(() {
        _patientProfile = results[0];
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
    if (_patientProfile == null) return;

    final updated = await context.push<bool>(
      '/patient-edit-profile',
      extra: {
        ..._patientProfile!,
        'firstName': _userProfile?['firstName'],
        'lastName': _userProfile?['lastName'],
      },
    );

    if (updated == true && mounted) {
      await _loadProfile();
    }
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
      ..showSnackBar(
        SnackBar(content: Text(message)),
      );
  }

  Future<void> _copyPatientId() async {
    final patientId = _patientProfile?['patientId'];

    if (patientId == null) return;

    await Clipboard.setData(
      ClipboardData(text: patientId.toString()),
    );

    if (!mounted) return;

    _showMessage('Patient ID copied');
  }

  Widget _sectionTitle(String title, IconData icon) {
    return Padding(
      padding: const EdgeInsets.only(
        bottom: 12,
        top: 24,
      ),
      child: Row(
        children: [
          Icon(
            icon,
            color: _secondary,
            size: 21,
          ),
          const SizedBox(width: 9),
          Text(
            title,
            style: TextStyle(
              fontSize: 16,
              fontWeight: FontWeight.bold,
              color: _primary,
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
    final displayValue =
        value == null || value.toString().trim().isEmpty
            ? 'Not provided'
            : value.toString();

    return Padding(
      padding: const EdgeInsets.only(bottom: 17),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            label,
            style: TextStyle(
              color: _muted,
              fontSize: 12,
            ),
          ),
          const SizedBox(height: 5),
          Text(
            displayValue,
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
    String? subtitle,
    required VoidCallback onTap,
    Color? iconColor,
    bool danger = false,
  }) {
    final effectiveIconColor = iconColor ?? _secondary;

    return Material(
      color: Colors.transparent,
      borderRadius: BorderRadius.circular(18),
      clipBehavior: Clip.antiAlias,
      child: ListTile(
        contentPadding: const EdgeInsets.symmetric(
          horizontal: 16,
          vertical: 5,
        ),
        leading: Container(
          width: 44,
          height: 44,
          decoration: BoxDecoration(
            color: effectiveIconColor.withValues(alpha: 0.10),
            borderRadius: BorderRadius.circular(13),
          ),
          child: Icon(
            icon,
            color: effectiveIconColor,
          ),
        ),
        title: Text(
          title,
          style: TextStyle(
            fontWeight: FontWeight.w600,
            color: danger ? _scheme.error : _text,
          ),
        ),
        subtitle: subtitle == null
            ? null
            : Text(
                subtitle,
                style: TextStyle(color: _muted),
              ),
        trailing: Icon(
          Icons.arrow_forward_ios,
          size: 16,
          color: _muted,
        ),
        onTap: onTap,
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    final patient = _patientProfile;
    final user = _userProfile;

    final firstName = user?['firstName']?.toString() ?? '';
    final lastName = user?['lastName']?.toString() ?? '';
    final fullName = '$firstName $lastName'.trim();

    return Scaffold(
      backgroundColor: _background,
      appBar: AppBar(
        backgroundColor: _surface,
        elevation: 0,
        title: Text(
          l10n.profile,
          style: TextStyle(
            fontWeight: FontWeight.bold,
            color: _primary,
          ),
        ),
        actions: [
          IconButton(
            tooltip: l10n.logout,
            onPressed: _logout,
            icon: Icon(
              Icons.logout_rounded,
              color: _primary,
            ),
          ),
          const SizedBox(width: 8),
        ],
      ),
      body: _loading
          ? Center(
              child: CircularProgressIndicator(
                color: _primary,
              ),
            )
          : patient == null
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
                        constraints: const BoxConstraints(
                          maxWidth: 600,
                        ),
                        child: Column(
                          crossAxisAlignment:
                              CrossAxisAlignment.stretch,
                          children: [
                            // Profile Header
                            Container(
                              padding: const EdgeInsets.all(24),
                              decoration: BoxDecoration(
                                gradient: LinearGradient(
                                  colors: [
                                    _primary,
                                    _primary.withValues(alpha: 0.82),
                                  ],
                                  begin: Alignment.topLeft,
                                  end: Alignment.bottomRight,
                                ),
                                borderRadius: BorderRadius.circular(22),
                              ),
                              child: Column(
                                children: [
                                  CircleAvatar(
                                    radius: 43,
                                    backgroundColor: _surface,
                                    child: Icon(
                                      Icons.person_rounded,
                                      size: 48,
                                      color: _primary,
                                    ),
                                  ),
                                  const SizedBox(height: 14),
                                  Text(
                                    fullName.isEmpty
                                        ? 'Patient'
                                        : fullName,
                                    textAlign: TextAlign.center,
                                    style: TextStyle(
                                      fontSize: 21,
                                      fontWeight: FontWeight.bold,
                                      color: _scheme.onPrimary,
                                    ),
                                  ),
                                  const SizedBox(height: 5),
                                  Text(
                                    'Patient Account',
                                    style: TextStyle(
                                      color: _scheme.onPrimary
                                          .withValues(alpha: 0.75),
                                      fontSize: 14,
                                    ),
                                  ),
                                ],
                              ),
                            ),

                            // Patient ID
                            if (patient['patientId'] != null) ...[
                              const SizedBox(height: 18),
                              Container(
                                padding: const EdgeInsets.all(18),
                                decoration: BoxDecoration(
                                  color: _surface,
                                  borderRadius:
                                      BorderRadius.circular(18),
                                ),
                                child: Row(
                                  children: [
                                    Icon(
                                      Icons.badge_outlined,
                                      color: _secondary,
                                    ),
                                    const SizedBox(width: 14),
                                    Expanded(
                                      child: Column(
                                        crossAxisAlignment:
                                            CrossAxisAlignment.start,
                                        children: [
                                          Text(
                                            l10n.patientIdLabel,
                                            style: TextStyle(
                                              color: _muted,
                                            ),
                                          ),
                                          const SizedBox(height: 4),
                                          Text(
                                            patient['patientId']
                                                .toString(),
                                            style: TextStyle(
                                              fontSize: 20,
                                              fontWeight:
                                                  FontWeight.bold,
                                              color: _primary,
                                            ),
                                          ),
                                        ],
                                      ),
                                    ),
                                    IconButton(
                                      tooltip: 'Copy ID',
                                      onPressed: _copyPatientId,
                                      icon: Icon(
                                        Icons.copy_rounded,
                                        color: _secondary,
                                      ),
                                    ),
                                  ],
                                ),
                              ),
                            ],

                            // Personal Information
                            _sectionTitle(
                              'Personal Information',
                              Icons.person_outline,
                            ),
                            _infoCard([
                              _infoItem('First Name', firstName),
                              _infoItem('Last Name', lastName),
                              _infoItem(
                                'Date of Birth',
                                patient['dateOfBirth'],
                              ),
                              _infoItem(
                                'Gender',
                                patient['gender'],
                              ),
                              _infoItem(
                                'Blood Type',
                                patient['bloodType'],
                              ),
                              _infoItem(
                                'Address',
                                patient['address'],
                              ),
                            ]),

                            // Emergency Contact
                            _sectionTitle(
                              'Emergency Contact',
                              Icons.emergency_outlined,
                            ),
                            _infoCard([
                              _infoItem(
                                'Contact Name',
                                patient['emergencyContactName'],
                              ),
                              _infoItem(
                                'Contact Phone',
                                patient['emergencyContactPhone'],
                              ),
                            ]),

                            const SizedBox(height: 18),

                            // Edit Profile
                            SizedBox(
                              height: 50,
                              child: ElevatedButton.icon(
                                onPressed: _editProfile,
                                icon: const Icon(
                                  Icons.edit_outlined,
                                ),
                                label: const Text('Edit Profile'),
                                style: ElevatedButton.styleFrom(
                                  backgroundColor: _secondary,
                                  foregroundColor: _scheme.onSecondary,
                                  shape: RoundedRectangleBorder(
                                    borderRadius:
                                        BorderRadius.circular(13),
                                  ),
                                ),
                              ),
                            ),

                            // Account Settings
                            _sectionTitle(
                              'Account Settings',
                              Icons.settings_outlined,
                            ),
                            Container(
                              decoration: BoxDecoration(
                                color: _surface,
                                borderRadius:
                                    BorderRadius.circular(18),
                              ),
                              child: Column(
                                children: [
                                  _actionTile(
                                    icon: Icons.lock_outline,
                                    title: l10n.changePassword,
                                    onTap: () => context.push(
                                      '/change-password',
                                    ),
                                  ),
                                  Divider(
                                    height: 1,
                                    indent: 70,
                                    color: _scheme.outlineVariant,
                                  ),
                                  _actionTile(
                                    icon: Icons.medical_services_outlined,
                                    title: l10n.becomeDoctor,
                                    subtitle:
                                        l10n.becomeDoctorSubtitle,
                                    onTap: () => context.push(
                                      '/patient-become-doctor',
                                    ),
                                  ),
                                ],
                              ),
                            ),

                            // Logout
                            const SizedBox(height: 24),
                            Container(
                              decoration: BoxDecoration(
                                color: _surface,
                                borderRadius:
                                    BorderRadius.circular(18),
                              ),
                              child: _actionTile(
                                icon: Icons.logout_rounded,
                                title: l10n.logout,
                                onTap: _logout,
                                iconColor: _scheme.error,
                                danger: true,
                              ),
                            ),

                            const SizedBox(height: 30),
                            Center(
                              child: Text(
                                'Shifa • Smart Healthcare',
                                style: TextStyle(
                                  color: _muted,
                                  fontSize: 12,
                                ),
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
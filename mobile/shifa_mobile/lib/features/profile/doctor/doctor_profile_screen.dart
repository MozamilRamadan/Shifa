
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

class _DoctorProfileScreenState
    extends ConsumerState<DoctorProfileScreen> {
  final _formKey = GlobalKey<FormState>();
  final _firstNameController = TextEditingController();
  final _lastNameController = TextEditingController();

  int? _doctorId;
  bool _loading = false;
  bool _initialized = false;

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

  @override
  void dispose() {
    _firstNameController.dispose();
    _lastNameController.dispose();
    super.dispose();
  }

  Future<void> _loadProfile() async {
    setState(() => _loading = true);

    try {
      final profile = await ref
          .read(profileRepositoryProvider)
          .getMyDoctorProfile();

      if (!mounted) return;

      _doctorId = int.tryParse(profile['doctorId'].toString());

      _firstNameController.text =
          profile['firstName']?.toString() ?? '';

      _lastNameController.text =
          profile['lastName']?.toString() ?? '';

      setState(() => _initialized = true);
    } catch (e) {
      if (!mounted) return;
      _showMessage(ApiErrorHandler.getMessage(e));
    } finally {
      if (mounted) {
        setState(() => _loading = false);
      }
    }
  }

  Future<void> _saveProfile() async {
    if (!_formKey.currentState!.validate()) return;

    setState(() => _loading = true);

    try {
      await ref.read(profileRepositoryProvider).updateMyProfile(
            firstName: _firstNameController.text.trim(),
            lastName: _lastNameController.text.trim(),
          );

      if (!mounted) return;

      _showMessage(
        AppLocalizations.of(context)!.profileUpdated,
      );
    } catch (e) {
      if (!mounted) return;
      _showMessage(ApiErrorHandler.getMessage(e));
    } finally {
      if (mounted) {
        setState(() => _loading = false);
      }
    }
  }

  Future<void> _logout() async {
    try {
      await ref.read(authControllerProvider.notifier).logout();
    } catch (_) {}

    if (mounted) {
      context.go('/login');
    }
  }

  Future<void> _copyDoctorId() async {
    if (_doctorId == null) return;

    await Clipboard.setData(
      ClipboardData(text: _doctorId.toString()),
    );

    if (!mounted) return;

    _showMessage('Doctor ID copied');
  }

  void _showMessage(String message) {
    ScaffoldMessenger.of(context)
      ..hideCurrentSnackBar()
      ..showSnackBar(
        SnackBar(content: Text(message)),
      );
  }

  Widget _sectionTitle(String title, IconData icon) {
    return Padding(
      padding: const EdgeInsets.only(
        top: 24,
        bottom: 12,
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
              color: _primary,
              fontSize: 16,
              fontWeight: FontWeight.bold,
            ),
          ),
        ],
      ),
    );
  }

  Widget _profileField({
    required String label,
    required TextEditingController controller,
    required String? Function(String?) validator,
  }) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 16),
      child: TextFormField(
        controller: controller,
        textCapitalization: TextCapitalization.words,
        style: TextStyle(color: _text),
        decoration: InputDecoration(
          labelText: label,
          labelStyle: TextStyle(color: _muted),
          prefixIcon: Icon(
            Icons.person_outline,
            color: _secondary,
          ),
          filled: true,
          fillColor: _background,
          border: OutlineInputBorder(
            borderRadius: BorderRadius.circular(14),
            borderSide: BorderSide.none,
          ),
          enabledBorder: OutlineInputBorder(
            borderRadius: BorderRadius.circular(14),
            borderSide: BorderSide.none,
          ),
          focusedBorder: OutlineInputBorder(
            borderRadius: BorderRadius.circular(14),
            borderSide: BorderSide(
              color: _secondary,
              width: 1.5,
            ),
          ),
          errorBorder: OutlineInputBorder(
            borderRadius: BorderRadius.circular(14),
            borderSide: BorderSide(
              color: _scheme.error,
            ),
          ),
          focusedErrorBorder: OutlineInputBorder(
            borderRadius: BorderRadius.circular(14),
            borderSide: BorderSide(
              color: _scheme.error,
              width: 1.5,
            ),
          ),
        ),
        validator: validator,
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
            color: danger ? _scheme.error : _text,
            fontWeight: FontWeight.w600,
          ),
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

    final fullName =
        '${_firstNameController.text} ${_lastNameController.text}'
            .trim();

    return Scaffold(
      backgroundColor: _background,
      appBar: AppBar(
        backgroundColor: _surface,
        elevation: 0,
        title: Text(
          l10n.profile,
          style: TextStyle(
            color: _primary,
            fontWeight: FontWeight.bold,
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
      body: _loading && !_initialized
          ? Center(
              child: CircularProgressIndicator(
                color: _primary,
              ),
            )
          : !_initialized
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
                        child: Form(
                          key: _formKey,
                          child: Column(
                            crossAxisAlignment:
                                CrossAxisAlignment.stretch,
                            children: [
                              // Doctor Header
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
                                  borderRadius:
                                      BorderRadius.circular(22),
                                ),
                                child: Column(
                                  children: [
                                    Container(
                                      padding: const EdgeInsets.all(5),
                                      decoration: BoxDecoration(
                                        shape: BoxShape.circle,
                                        border: Border.all(
                                          color: _scheme.onPrimary
                                              .withValues(alpha: 0.7),
                                          width: 2,
                                        ),
                                      ),
                                      child: CircleAvatar(
                                        radius: 43,
                                        backgroundColor: _surface,
                                        child: Icon(
                                          Icons.medical_services_rounded,
                                          size: 45,
                                          color: _primary,
                                        ),
                                      ),
                                    ),
                                    const SizedBox(height: 14),
                                    Text(
                                      fullName.isEmpty
                                          ? 'Doctor'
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
                                      'Doctor Account',
                                      style: TextStyle(
                                        color: _scheme.onPrimary
                                            .withValues(alpha: 0.75),
                                        fontSize: 14,
                                      ),
                                    ),
                                  ],
                                ),
                              ),

                              // Doctor ID
                              if (_doctorId != null) ...[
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
                                      Container(
                                        padding:
                                            const EdgeInsets.all(12),
                                        decoration: BoxDecoration(
                                          color: _secondary.withValues(
                                            alpha: 0.12,
                                          ),
                                          borderRadius:
                                              BorderRadius.circular(12),
                                        ),
                                        child: Icon(
                                          Icons.badge_outlined,
                                          color: _secondary,
                                        ),
                                      ),
                                      const SizedBox(width: 14),
                                      Expanded(
                                        child: Column(
                                          crossAxisAlignment:
                                              CrossAxisAlignment.start,
                                          children: [
                                            Text(
                                              'Doctor ID',
                                              style: TextStyle(
                                                color: _muted,
                                                fontSize: 12,
                                              ),
                                            ),
                                            const SizedBox(height: 4),
                                            SelectableText(
                                              _doctorId.toString(),
                                              style: TextStyle(
                                                fontSize: 20,
                                                fontWeight:
                                                    FontWeight.bold,
                                                color: _primary,
                                                letterSpacing: 1,
                                              ),
                                            ),
                                          ],
                                        ),
                                      ),
                                      IconButton(
                                        tooltip: 'Copy ID',
                                        onPressed: _copyDoctorId,
                                        icon: Icon(
                                          Icons.copy_rounded,
                                          color: _secondary,
                                        ),
                                      ),
                                    ],
                                  ),
                                ),
                              ],

                              // Professional Information
                              _sectionTitle(
                                'Professional Information',
                                Icons.person_outline,
                              ),

                              Container(
                                padding: const EdgeInsets.all(18),
                                decoration: BoxDecoration(
                                  color: _surface,
                                  borderRadius:
                                      BorderRadius.circular(18),
                                ),
                                child: Column(
                                  children: [
                                    _profileField(
                                      label: l10n.firstName,
                                      controller: _firstNameController,
                                      validator: (value) =>
                                          value == null ||
                                                  value.trim().isEmpty
                                              ? l10n.firstNameRequired
                                              : null,
                                    ),
                                    _profileField(
                                      label: l10n.lastName,
                                      controller: _lastNameController,
                                      validator: (value) =>
                                          value == null ||
                                                  value.trim().isEmpty
                                              ? l10n.lastNameRequired
                                              : null,
                                    ),
                                    SizedBox(
                                      width: double.infinity,
                                      height: 50,
                                      child: ElevatedButton(
                                        onPressed:
                                            _loading ? null : _saveProfile,
                                        style: ElevatedButton.styleFrom(
                                          backgroundColor: _secondary,
                                          foregroundColor:
                                              _scheme.onSecondary,
                                          shape: RoundedRectangleBorder(
                                            borderRadius:
                                                BorderRadius.circular(13),
                                          ),
                                        ),
                                        child: _loading
                                            ? SizedBox(
                                                width: 21,
                                                height: 21,
                                                child:
                                                    CircularProgressIndicator(
                                                  strokeWidth: 2,
                                                  color:
                                                      _scheme.onSecondary,
                                                ),
                                              )
                                            : Text(l10n.saveChanges),
                                      ),
                                    ),
                                  ],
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
                                child: _actionTile(
                                  icon: Icons.lock_outline,
                                  title: l10n.changePassword,
                                  iconColor: _secondary,
                                  onTap: () => context.push(
                                    '/change-password',
                                  ),
                                ),
                              ),

                              const SizedBox(height: 24),

                              // Logout
                              Container(
                                decoration: BoxDecoration(
                                  color: _surface,
                                  borderRadius:
                                      BorderRadius.circular(18),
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
                ),
    );
  }
}

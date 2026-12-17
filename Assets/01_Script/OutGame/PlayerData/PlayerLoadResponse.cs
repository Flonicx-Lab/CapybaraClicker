using System;
using System.Globalization;
using UnityEngine;

// 계정 데이터의 소유자와 서버 시각 및 버전을 함께 검증한다.
[Serializable]
public class PlayerLoadResponse
{
    private const int SupportedSchemaVersion = 1;
    private readonly System.Diagnostics.Stopwatch _age = System.Diagnostics.Stopwatch.StartNew();

    [SerializeField] private int _schemaVersion;
    [SerializeField] private string _accountEmail;
    [SerializeField] private string _serverTime;
    [SerializeField] private string _attendanceTableVersion;
    [SerializeField] private long _revision;
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private int _rouletteSlot; // 룰렛 응답에만 온다

    public DateTimeOffset ServerTime => DateTimeOffset.Parse(_serverTime, CultureInfo.InvariantCulture).Add(_age.Elapsed);
    public string AttendanceTableVersion => _attendanceTableVersion;
    public long Revision => _revision;
    public PlayerData PlayerData => _playerData;
    public int RouletteSlot => _rouletteSlot;

    public void Validate(string email)
    {
        if (_schemaVersion != SupportedSchemaVersion || _accountEmail != email ||
            _playerData == null || _revision < 0 || string.IsNullOrEmpty(_attendanceTableVersion))
        {
            throw new InvalidOperationException("로드 응답의 계정이나 데이터 버전을 확인할 수 없습니다.");
        }

        DateTimeOffset.Parse(_serverTime, CultureInfo.InvariantCulture);
        _playerData.Validate();
    }
}

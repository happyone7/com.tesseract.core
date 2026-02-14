# Changelog

## [1.1.0] - 2026-02-14
### Fixed
- Singleton: `_applicationIsQuitting` race condition fixed with `volatile` keyword
- Singleton: Added `OnDestroy` to clear instance reference and prevent stale references
- Singleton: Removed duplicate log warning on destroy
- SelectByWeight: Replaced `Debug.Assert` (stripped in release) with proper exceptions
- SelectIndexByWeight: Safe fallback on overflow instead of crash
- WeightRandom: Added null/empty array guard and zero-sum protection
- WeightRandom: Float precision fallback returns last element instead of -1
- WeightRandom(List): Eliminated unnecessary ToArray() allocation
- CustomDictionary.Add: Returns bool and logs warning on duplicate key instead of silent fail
- CustomDictionary.OnAfterDeserialize: Added warning log for duplicate keys and count mismatch
- CustomDictionary.Remove: Simplified to avoid redundant keys/values list manipulation
- GetRandomWithInterval: Added interval <= 0 guard

### Added
- Singleton: `HasInstance` static property for safe null-check without triggering auto-creation

## [1.0.0] - 2026-02-14
### Added
- Singleton<T> base class for MonoBehaviour singletons
- Collection extensions: GetRandom, GetRandomIndex, SelectByWeight, IsEmpty
- GameObject extensions: GetOrAddComponent, GetComponentNoGarbage
- Math extensions: GetRandomPointInCircle, GetMirrorPosition
- Misc extensions: FormatTime, ToHex, WeightRandom, GetRandomWithInterval
- CustomDictionary<TKey, TValue>: Unity-serializable dictionary
- HideOnTime: auto-hide MonoBehaviour utility

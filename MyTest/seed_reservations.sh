#!/bin/bash

API_URL="http://localhost:5195/api/Reservation"

# 서울시 구 이름
THEATERS=("강서" "양천" "마포" "용산" "서대문" "성동" "송파" "강남" "도봉" "노원")

# 영화 제목 (쉼표 ❌ → 공백 ✅)
MOVIES=("Inception" "Spider Man" "Batman Begins" "Interstellar" "Oppenheimer" "Holy Motors" "Boyhood" "Parasite" "Whiplash" "Drive" "La La Land")

# 성별
GENDERS=("male" "female")

echo "== 🎥 1,000건 예매 기록 생성 시작 =="

for i in $(seq 1 1000); do
  THEATER=${THEATERS[$RANDOM % ${#THEATERS[@]}]}
  MOVIE=${MOVIES[$RANDOM % ${#MOVIES[@]}]}
  GENDER=${GENDERS[$RANDOM % 2]}
  AGE=$((RANDOM % 60 + 10)) # 10~70
  STARTH=$((RANDOM % 24))
  STARTM=$((RANDOM % 60))
  ENDH=$(((STARTH + 2) % 24))
  ENDM=$((RANDOM % 60))
  ROW=$((RANDOM % 10 + 1))
  COL=$((RANDOM % 10 + 1))
  DISCOUNT=$((RANDOM % 2))

  curl -s -X POST "$API_URL" \
    -H "Content-Type: application/json" \
    -d "{
      \"theaterDistrict\":\"$THEATER\",
      \"movieTitle\":\"$MOVIE\",
      \"startHour\":$STARTH,
      \"startMinute\":$STARTM,
      \"endHour\":$ENDH,
      \"endMinute\":$ENDM,
      \"gender\":\"$GENDER\",
      \"age\":$AGE,
      \"seatRow\":$ROW,
      \"seatColumn\":$COL,
      \"isMembershipDiscount\":$([ $DISCOUNT -eq 1 ] && echo true || echo false)
    }" > /dev/null

  # 과도한 부하 방지용 짧은 대기 (0.02초)
  sleep 0.02
done

echo "== ✅ 1,000건 예매 데이터 등록 완료! =="

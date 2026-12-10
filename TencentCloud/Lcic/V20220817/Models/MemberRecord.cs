/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Lcic.V20220817.Models
{
    using System.Collections.Generic;

    public class MemberRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用户ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 用户名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// 在线时长，单位秒。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PresentTime")]
        public ulong? PresentTime{ get; set; }

        /// <summary>
        /// 是否开启摄像头。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Camera")]
        public ulong? Camera{ get; set; }

        /// <summary>
        /// 是否开启麦克风。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mic")]
        public ulong? Mic{ get; set; }

        /// <summary>
        /// 是否禁言。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Silence")]
        public ulong? Silence{ get; set; }

        /// <summary>
        /// 回答问题数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnswerQuestions")]
        public ulong? AnswerQuestions{ get; set; }

        /// <summary>
        /// 举手数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandUps")]
        public ulong? HandUps{ get; set; }

        /// <summary>
        /// 首次进入房间的unix时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstJoinTimestamp")]
        public ulong? FirstJoinTimestamp{ get; set; }

        /// <summary>
        /// 最后一次退出房间的unix时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastQuitTimestamp")]
        public ulong? LastQuitTimestamp{ get; set; }

        /// <summary>
        /// 奖励次数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rewords")]
        public ulong? Rewords{ get; set; }

        /// <summary>
        /// 用户IP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPAddress")]
        public string IPAddress{ get; set; }

        /// <summary>
        /// 用户位置信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// 用户设备平台信息。0:unknown  1:windows  2:mac  3:android  4:ios  5:web   6:h5   7:miniprogram （小程序）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Device")]
        public long? Device{ get; set; }

        /// <summary>
        /// 每个成员上麦次数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerMemberMicCount")]
        public long? PerMemberMicCount{ get; set; }

        /// <summary>
        /// 每个成员发送消息数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PerMemberMessageCount")]
        public long? PerMemberMessageCount{ get; set; }

        /// <summary>
        /// 用户角色。0代表学生；1代表老师； 2助教；3巡课。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public ulong? Role{ get; set; }

        /// <summary>
        /// 上课班号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 子上课班号
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubGroupId")]
        public string[] SubGroupId{ get; set; }

        /// <summary>
        /// 本堂课用户是否上过台。0 否；1 是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stage")]
        public long? Stage{ get; set; }

        /// <summary>
        /// 用户状态。0为未到，1为在线，2为离线，3为被踢，4为永久被踢，5为暂时掉线
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentState")]
        public ulong? CurrentState{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "PresentTime", this.PresentTime);
            this.SetParamSimple(map, prefix + "Camera", this.Camera);
            this.SetParamSimple(map, prefix + "Mic", this.Mic);
            this.SetParamSimple(map, prefix + "Silence", this.Silence);
            this.SetParamSimple(map, prefix + "AnswerQuestions", this.AnswerQuestions);
            this.SetParamSimple(map, prefix + "HandUps", this.HandUps);
            this.SetParamSimple(map, prefix + "FirstJoinTimestamp", this.FirstJoinTimestamp);
            this.SetParamSimple(map, prefix + "LastQuitTimestamp", this.LastQuitTimestamp);
            this.SetParamSimple(map, prefix + "Rewords", this.Rewords);
            this.SetParamSimple(map, prefix + "IPAddress", this.IPAddress);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamSimple(map, prefix + "Device", this.Device);
            this.SetParamSimple(map, prefix + "PerMemberMicCount", this.PerMemberMicCount);
            this.SetParamSimple(map, prefix + "PerMemberMessageCount", this.PerMemberMessageCount);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamArraySimple(map, prefix + "SubGroupId.", this.SubGroupId);
            this.SetParamSimple(map, prefix + "Stage", this.Stage);
            this.SetParamSimple(map, prefix + "CurrentState", this.CurrentState);
        }
    }
}


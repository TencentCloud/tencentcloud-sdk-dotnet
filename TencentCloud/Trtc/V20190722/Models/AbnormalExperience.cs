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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class AbnormalExperience : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用户ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 异常体验ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExperienceId")]
        public ulong? ExperienceId{ get; set; }

        /// <summary>
        /// 字符串房间号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public string RoomId{ get; set; }

        /// <summary>
        /// 异常事件数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AbnormalEventList")]
        public AbnormalEvent[] AbnormalEventList{ get; set; }

        /// <summary>
        /// 异常事件的上报时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventTime")]
        public ulong? EventTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "ExperienceId", this.ExperienceId);
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
            this.SetParamArrayObj(map, prefix + "AbnormalEventList.", this.AbnormalEventList);
            this.SetParamSimple(map, prefix + "EventTime", this.EventTime);
        }
    }
}


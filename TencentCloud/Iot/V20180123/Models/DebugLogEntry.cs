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

namespace TencentCloud.Iot.V20180123.Models
{
    using System.Collections.Generic;

    public class DebugLogEntry : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 日志id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 行为（事件）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Event")]
        public string Event{ get; set; }

        /// <summary>
        /// shadow/action/mqtt, 分别表示：影子/规则引擎/上下线日志
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public string LogType{ get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public ulong? Timestamp{ get; set; }

        /// <summary>
        /// success/fail
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public string Result{ get; set; }

        /// <summary>
        /// 日志详细内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public string Data{ get; set; }

        /// <summary>
        /// 数据来源topic
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Topic")]
        public string Topic{ get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Event", this.Event);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "Result", this.Result);
            this.SetParamSimple(map, prefix + "Data", this.Data);
            this.SetParamSimple(map, prefix + "Topic", this.Topic);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
        }
    }
}


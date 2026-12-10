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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class HistoryJob : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 操作类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationType")]
        public string OperationType{ get; set; }

        /// <summary>
        /// 扩容类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpandType")]
        public string ExpandType{ get; set; }

        /// <summary>
        /// 扩容开始时间
        /// 说明：此项显示的格式是 int 类型的 unix 时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// 扩容结束时间
        /// 说明：此项显示的格式是 int 类型的 unix 时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// 扩容前核数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldCpu")]
        public long? OldCpu{ get; set; }

        /// <summary>
        /// 扩容后核数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewCpu")]
        public long? NewCpu{ get; set; }

        /// <summary>
        /// 增减的cpu数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendCPUNum")]
        public long? ExtendCPUNum{ get; set; }

        /// <summary>
        /// extend_failed操作上报
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Error")]
        public string Error{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OperationType", this.OperationType);
            this.SetParamSimple(map, prefix + "ExpandType", this.ExpandType);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "OldCpu", this.OldCpu);
            this.SetParamSimple(map, prefix + "NewCpu", this.NewCpu);
            this.SetParamSimple(map, prefix + "ExtendCPUNum", this.ExtendCPUNum);
            this.SetParamSimple(map, prefix + "Error", this.Error);
        }
    }
}


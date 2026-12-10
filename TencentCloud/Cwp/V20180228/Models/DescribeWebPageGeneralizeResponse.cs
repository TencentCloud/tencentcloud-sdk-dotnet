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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class DescribeWebPageGeneralizeResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 防护监测 0 未开启 1 已开启 2 异常
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectMonitor")]
        public ulong? ProtectMonitor{ get; set; }

        /// <summary>
        /// 防护目录数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectDirNum")]
        public ulong? ProtectDirNum{ get; set; }

        /// <summary>
        /// 防护文件数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectFileNum")]
        public ulong? ProtectFileNum{ get; set; }

        /// <summary>
        /// 篡改文件数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TamperFileNum")]
        public ulong? TamperFileNum{ get; set; }

        /// <summary>
        /// 篡改数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TamperNum")]
        public ulong? TamperNum{ get; set; }

        /// <summary>
        /// 今日防护数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectToday")]
        public ulong? ProtectToday{ get; set; }

        /// <summary>
        /// 防护主机数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectHostNum")]
        public ulong? ProtectHostNum{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProtectMonitor", this.ProtectMonitor);
            this.SetParamSimple(map, prefix + "ProtectDirNum", this.ProtectDirNum);
            this.SetParamSimple(map, prefix + "ProtectFileNum", this.ProtectFileNum);
            this.SetParamSimple(map, prefix + "TamperFileNum", this.TamperFileNum);
            this.SetParamSimple(map, prefix + "TamperNum", this.TamperNum);
            this.SetParamSimple(map, prefix + "ProtectToday", this.ProtectToday);
            this.SetParamSimple(map, prefix + "ProtectHostNum", this.ProtectHostNum);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}


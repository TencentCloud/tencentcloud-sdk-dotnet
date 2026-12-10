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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeBanStatusResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>(已废弃) 阻断开关状态: 0 -- 关闭  1 -- 高级阻断 2 -- 基础阻断(只阻断情报库黑ip)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>是否弹窗提示信息 false: 关闭，true: 开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShowTips")]
        public bool? ShowTips{ get; set; }

        /// <summary>
        /// <p>是否开启智能过白模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenSmartMode")]
        public bool? OpenSmartMode{ get; set; }

        /// <summary>
        /// <p>是否开启情报IP阻断</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanBlackIp")]
        public bool? BanBlackIp{ get; set; }

        /// <summary>
        /// <p>是否开启漏洞IP阻断</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanVulIp")]
        public bool? BanVulIp{ get; set; }

        /// <summary>
        /// <p>是否开启规则阻断</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanByRule")]
        public bool? BanByRule{ get; set; }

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
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ShowTips", this.ShowTips);
            this.SetParamSimple(map, prefix + "OpenSmartMode", this.OpenSmartMode);
            this.SetParamSimple(map, prefix + "BanBlackIp", this.BanBlackIp);
            this.SetParamSimple(map, prefix + "BanVulIp", this.BanVulIp);
            this.SetParamSimple(map, prefix + "BanByRule", this.BanByRule);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}


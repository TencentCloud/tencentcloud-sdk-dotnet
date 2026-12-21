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

    public class DescribeBruteAttackConfigEDRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>自定义规则（判定规则）当前生效档位，1-5条；IsDefault=true时为默认规则集的展示子集（默认3条）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public BruteAttackConfigRuleEDR[] Rules{ get; set; }

        /// <summary>
        /// <p>自定义规则阻断开关：0-关 1-开</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanByRule")]
        public ulong? BanByRule{ get; set; }

        /// <summary>
        /// <p>内置黑IP阻断开关：0-关 1-开</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanBlackIp")]
        public ulong? BanBlackIp{ get; set; }

        /// <summary>
        /// <p>内置漏洞IP阻断开关：0-关 1-开</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanVulIp")]
        public ulong? BanVulIp{ get; set; }

        /// <summary>
        /// <p>阻断时长，单位秒；IsDefault=true时为默认值3600</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanTtl")]
        public ulong? BanTtl{ get; set; }

        /// <summary>
        /// <p>自定义规则生效资产范围：0-指定主机（CustomQuuids或CustomTagIds命中） 1-全部主机</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomScope")]
        public ulong? CustomScope{ get; set; }

        /// <summary>
        /// <p>自定义规则-自选主机QUUID列表（CustomScope=0时有效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomQuuids")]
        public string[] CustomQuuids{ get; set; }

        /// <summary>
        /// <p>自定义规则-剔除主机QUUID列表，优先级最高，对所有CustomScope生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomExcludeQuuids")]
        public string[] CustomExcludeQuuids{ get; set; }

        /// <summary>
        /// <p>自定义规则-安全中心标签ID列表（CustomScope=0时与CustomQuuids为或关系）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomTagIds")]
        public string[] CustomTagIds{ get; set; }

        /// <summary>
        /// <p>内置规则生效资产范围：0-指定主机（SystemQuuids或SystemTagIds命中） 1-全部主机</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemScope")]
        public ulong? SystemScope{ get; set; }

        /// <summary>
        /// <p>内置规则-自选主机QUUID列表（SystemScope=0时有效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemQuuids")]
        public string[] SystemQuuids{ get; set; }

        /// <summary>
        /// <p>内置规则-剔除主机QUUID列表，优先级最高，对所有SystemScope生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemExcludeQuuids")]
        public string[] SystemExcludeQuuids{ get; set; }

        /// <summary>
        /// <p>内置规则-安全中心标签ID列表（SystemScope=0时与SystemQuuids为或关系）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemTagIds")]
        public string[] SystemTagIds{ get; set; }

        /// <summary>
        /// <p>true表示该租户从未保存过判定规则，Rules与BanTtl为默认值（未落库）；false表示库中已保存的配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public bool? IsDefault{ get; set; }

        /// <summary>
        /// <p>最近修改时间（YYYY-MM-DD HH:MM:SS），IsDefault=true时为空串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>是否开启智能过白</p><p>枚举值：</p><ul><li>0： 关闭</li><li>1： 开启</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenSmartMode")]
        public long? OpenSmartMode{ get; set; }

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
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
            this.SetParamSimple(map, prefix + "BanByRule", this.BanByRule);
            this.SetParamSimple(map, prefix + "BanBlackIp", this.BanBlackIp);
            this.SetParamSimple(map, prefix + "BanVulIp", this.BanVulIp);
            this.SetParamSimple(map, prefix + "BanTtl", this.BanTtl);
            this.SetParamSimple(map, prefix + "CustomScope", this.CustomScope);
            this.SetParamArraySimple(map, prefix + "CustomQuuids.", this.CustomQuuids);
            this.SetParamArraySimple(map, prefix + "CustomExcludeQuuids.", this.CustomExcludeQuuids);
            this.SetParamArraySimple(map, prefix + "CustomTagIds.", this.CustomTagIds);
            this.SetParamSimple(map, prefix + "SystemScope", this.SystemScope);
            this.SetParamArraySimple(map, prefix + "SystemQuuids.", this.SystemQuuids);
            this.SetParamArraySimple(map, prefix + "SystemExcludeQuuids.", this.SystemExcludeQuuids);
            this.SetParamArraySimple(map, prefix + "SystemTagIds.", this.SystemTagIds);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "OpenSmartMode", this.OpenSmartMode);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}


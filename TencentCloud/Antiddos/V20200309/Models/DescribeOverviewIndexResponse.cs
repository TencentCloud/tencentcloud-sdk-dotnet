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

namespace TencentCloud.Antiddos.V20200309.Models
{
    using System.Collections.Generic;

    public class DescribeOverviewIndexResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// IP总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllIpCount")]
        public ulong? AllIpCount{ get; set; }

        /// <summary>
        /// 高防IP总数（包含高防包+高防IP）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiddosIpCount")]
        public ulong? AntiddosIpCount{ get; set; }

        /// <summary>
        /// 攻击IP总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackIpCount")]
        public ulong? AttackIpCount{ get; set; }

        /// <summary>
        /// 封堵IP总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockIpCount")]
        public ulong? BlockIpCount{ get; set; }

        /// <summary>
        /// 高防域名总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiddosDomainCount")]
        public ulong? AntiddosDomainCount{ get; set; }

        /// <summary>
        /// 攻击域名总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackDomainCount")]
        public ulong? AttackDomainCount{ get; set; }

        /// <summary>
        /// 攻击流量峰值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxAttackFlow")]
        public ulong? MaxAttackFlow{ get; set; }

        /// <summary>
        /// 当前最近一条攻击中的起始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewAttackTime")]
        public string NewAttackTime{ get; set; }

        /// <summary>
        /// 当前最近一条攻击中的IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewAttackIp")]
        public string NewAttackIp{ get; set; }

        /// <summary>
        /// 当前最近一条攻击中的攻击类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewAttackType")]
        public string NewAttackType{ get; set; }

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
            this.SetParamSimple(map, prefix + "AllIpCount", this.AllIpCount);
            this.SetParamSimple(map, prefix + "AntiddosIpCount", this.AntiddosIpCount);
            this.SetParamSimple(map, prefix + "AttackIpCount", this.AttackIpCount);
            this.SetParamSimple(map, prefix + "BlockIpCount", this.BlockIpCount);
            this.SetParamSimple(map, prefix + "AntiddosDomainCount", this.AntiddosDomainCount);
            this.SetParamSimple(map, prefix + "AttackDomainCount", this.AttackDomainCount);
            this.SetParamSimple(map, prefix + "MaxAttackFlow", this.MaxAttackFlow);
            this.SetParamSimple(map, prefix + "NewAttackTime", this.NewAttackTime);
            this.SetParamSimple(map, prefix + "NewAttackIp", this.NewAttackIp);
            this.SetParamSimple(map, prefix + "NewAttackType", this.NewAttackType);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}


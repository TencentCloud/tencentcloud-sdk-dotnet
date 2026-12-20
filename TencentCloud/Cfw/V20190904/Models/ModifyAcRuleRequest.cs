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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class ModifyAcRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public RuleInfoData[] Data{ get; set; }

        /// <summary>
        /// NAT地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// VPC 间防火墙两个 VPC 之间的边 ID，可通过 DescribeVpcFwGroupSwitch 或 DescribeVpcAclEdgeRange 接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeId")]
        public string EdgeId{ get; set; }

        /// <summary>
        /// 访问规则状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public long? Enable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "EdgeId", this.EdgeId);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
        }
    }
}


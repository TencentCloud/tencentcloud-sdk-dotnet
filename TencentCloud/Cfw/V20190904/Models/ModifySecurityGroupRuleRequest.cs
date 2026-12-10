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

    public class ModifySecurityGroupRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 方向，0：出站，1：入站，默认1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public ulong? Direction{ get; set; }

        /// <summary>
        /// 编辑后是否启用规则，0：不启用，1：启用，默认1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public ulong? Enable{ get; set; }

        /// <summary>
        /// 编辑的企业安全组规则数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public SecurityGroupListData[] Data{ get; set; }

        /// <summary>
        /// 编辑的企业安全组规则的原始执行顺序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SgRuleOriginSequence")]
        public ulong? SgRuleOriginSequence{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamSimple(map, prefix + "SgRuleOriginSequence", this.SgRuleOriginSequence);
        }
    }
}


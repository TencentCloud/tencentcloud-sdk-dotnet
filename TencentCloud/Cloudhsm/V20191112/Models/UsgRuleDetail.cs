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

namespace TencentCloud.Cloudhsm.V20191112.Models
{
    using System.Collections.Generic;

    public class UsgRuleDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 入站规则
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InBound")]
        public UsgPolicy[] InBound{ get; set; }

        /// <summary>
        /// 出站规则
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutBound")]
        public UsgPolicy[] OutBound{ get; set; }

        /// <summary>
        /// 安全组Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SgId")]
        public string SgId{ get; set; }

        /// <summary>
        /// 安全组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SgName")]
        public string SgName{ get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SgRemark")]
        public string SgRemark{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public long? Version{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "InBound.", this.InBound);
            this.SetParamArrayObj(map, prefix + "OutBound.", this.OutBound);
            this.SetParamSimple(map, prefix + "SgId", this.SgId);
            this.SetParamSimple(map, prefix + "SgName", this.SgName);
            this.SetParamSimple(map, prefix + "SgRemark", this.SgRemark);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Version", this.Version);
        }
    }
}


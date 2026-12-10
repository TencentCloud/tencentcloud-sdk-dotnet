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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class EvaluationResource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 计费与资源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// 计费与资源 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// 资源组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupName")]
        public string ResourceGroupName{ get; set; }

        /// <summary>
        /// 计费与资源 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resources")]
        public ResourceInfo Resources{ get; set; }

        /// <summary>
        /// 资源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// 后付费资源信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypeAlias")]
        public string InstanceTypeAlias{ get; set; }

        /// <summary>
        /// 单副本下的实例数，仅在部署类型为DIST时生效，默认1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstancePerReplicas")]
        public long? InstancePerReplicas{ get; set; }

        /// <summary>
        /// 部署类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployType")]
        public string DeployType{ get; set; }

        /// <summary>
        /// 资源组类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupSWType")]
        public string ResourceGroupSWType{ get; set; }

        /// <summary>
        /// <p>资源供应属性；SupplyType: TIDE 潮汐 / SPOT 竞价 / 空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceSupplyAttribute")]
        public ResourceSupplyAttribute ResourceSupplyAttribute{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamSimple(map, prefix + "ResourceGroupName", this.ResourceGroupName);
            this.SetParamObj(map, prefix + "Resources.", this.Resources);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "InstanceTypeAlias", this.InstanceTypeAlias);
            this.SetParamSimple(map, prefix + "InstancePerReplicas", this.InstancePerReplicas);
            this.SetParamSimple(map, prefix + "DeployType", this.DeployType);
            this.SetParamSimple(map, prefix + "ResourceGroupSWType", this.ResourceGroupSWType);
            this.SetParamObj(map, prefix + "ResourceSupplyAttribute.", this.ResourceSupplyAttribute);
        }
    }
}


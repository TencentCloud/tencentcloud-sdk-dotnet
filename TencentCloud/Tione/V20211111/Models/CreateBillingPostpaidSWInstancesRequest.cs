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

    public class CreateBillingPostpaidSWInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// <p>TI工作空间ID</p><p>使用非默认空间必须填写工作空间ID，使用默认空间无需填写工作空间ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// 纳管的CVM节点列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVMInstanceIds")]
        public string[] CVMInstanceIds{ get; set; }

        /// <summary>
        /// 第三方节点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalNodes")]
        public ExternalNode[] ExternalNodes{ get; set; }

        /// <summary>
        /// 竞价资源购买节点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpotPaidNodes")]
        public SpotPaidNode[] SpotPaidNodes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamArraySimple(map, prefix + "CVMInstanceIds.", this.CVMInstanceIds);
            this.SetParamArrayObj(map, prefix + "ExternalNodes.", this.ExternalNodes);
            this.SetParamArrayObj(map, prefix + "SpotPaidNodes.", this.SpotPaidNodes);
        }
    }
}


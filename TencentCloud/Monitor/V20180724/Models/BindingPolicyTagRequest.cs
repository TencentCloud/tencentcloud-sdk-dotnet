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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class BindingPolicyTagRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 固定取值 monitor
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// 策略ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// 用于实例、实例组绑定和解绑接口（BindingPolicyObject、UnBindingAllPolicyObject、UnBindingPolicyObject）的策略 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// 策略标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public PolicyTag Tag{ get; set; }

        /// <summary>
        /// 实例分组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceGroupId")]
        public long? InstanceGroupId{ get; set; }

        /// <summary>
        /// 批量绑定标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchTag")]
        public PolicyTag[] BatchTag{ get; set; }

        /// <summary>
        /// 是否同步eb
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EbEventFlag")]
        public long? EbEventFlag{ get; set; }

        /// <summary>
        /// 事件配置的告警
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EbSubject")]
        public string EbSubject{ get; set; }

        /// <summary>
        /// 标识标签取交/并集关系
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagOperation")]
        public string TagOperation{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamObj(map, prefix + "Tag.", this.Tag);
            this.SetParamSimple(map, prefix + "InstanceGroupId", this.InstanceGroupId);
            this.SetParamArrayObj(map, prefix + "BatchTag.", this.BatchTag);
            this.SetParamSimple(map, prefix + "EbEventFlag", this.EbEventFlag);
            this.SetParamSimple(map, prefix + "EbSubject", this.EbSubject);
            this.SetParamSimple(map, prefix + "TagOperation", this.TagOperation);
        }
    }
}


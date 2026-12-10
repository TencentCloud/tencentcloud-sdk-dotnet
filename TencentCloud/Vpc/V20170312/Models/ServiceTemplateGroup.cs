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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class ServiceTemplateGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 协议端口模板集合实例ID，例如：ppmg-2klmrefu。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTemplateGroupId")]
        public string ServiceTemplateGroupId{ get; set; }

        /// <summary>
        /// 协议端口模板集合名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTemplateGroupName")]
        public string ServiceTemplateGroupName{ get; set; }

        /// <summary>
        /// 协议端口模板实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTemplateIdSet")]
        public string[] ServiceTemplateIdSet{ get; set; }

        /// <summary>
        /// 创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 最后更新时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedTime")]
        public string UpdatedTime{ get; set; }

        /// <summary>
        /// 协议端口模板实例信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTemplateSet")]
        public ServiceTemplate[] ServiceTemplateSet{ get; set; }

        /// <summary>
        /// 标签键值对。	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSet")]
        public Tag[] TagSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceTemplateGroupId", this.ServiceTemplateGroupId);
            this.SetParamSimple(map, prefix + "ServiceTemplateGroupName", this.ServiceTemplateGroupName);
            this.SetParamArraySimple(map, prefix + "ServiceTemplateIdSet.", this.ServiceTemplateIdSet);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "UpdatedTime", this.UpdatedTime);
            this.SetParamArrayObj(map, prefix + "ServiceTemplateSet.", this.ServiceTemplateSet);
            this.SetParamArrayObj(map, prefix + "TagSet.", this.TagSet);
        }
    }
}


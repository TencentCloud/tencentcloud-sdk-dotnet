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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class CreatePrepareFlowGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>执行本接口操作的员工信息。<br>注: <code>在调用此接口时，请确保指定的员工已获得所需的接口调用权限，并具备接口传入的相应资源的数据权限。</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public UserInfo Operator{ get; set; }

        /// <summary>
        /// <p>合同（流程）组名称（可自定义此名称），长度不能超过200，只能由中文、字母、数字和下划线组成。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupName")]
        public string FlowGroupName{ get; set; }

        /// <summary>
        /// <p>合同（流程）组的子合同信息，支持2-50个子合同</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupInfos")]
        public FlowGroupInfo[] FlowGroupInfos{ get; set; }

        /// <summary>
        /// <p>资源类型，取值有： <ul><li> <strong>1</strong>：模板</li> <li> <strong>2</strong>：文件</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public long? ResourceType{ get; set; }

        /// <summary>
        /// <p>代理企业和员工的信息。<br>在集团企业代理子企业操作的场景中，需设置此参数。在此情境下，ProxyOrganizationId（子企业的组织ID）为必填项。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Agent")]
        public Agent Agent{ get; set; }

        /// <summary>
        /// <p>合同组发起控制参数，例如FlowGroupNeedWorkflow，表示开启嵌入式合同组发起审批</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupOptions")]
        public FlowGroupOptions FlowGroupOptions{ get; set; }

        /// <summary>
        /// <p>合同组类型，发起合同组后会应用到所有子合同</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupType")]
        public string FlowGroupType{ get; set; }

        /// <summary>
        /// <p>合同组过期时间，发起合同组后会应用到所有子合同</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupDeadline")]
        public long? FlowGroupDeadline{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Operator.", this.Operator);
            this.SetParamSimple(map, prefix + "FlowGroupName", this.FlowGroupName);
            this.SetParamArrayObj(map, prefix + "FlowGroupInfos.", this.FlowGroupInfos);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamObj(map, prefix + "Agent.", this.Agent);
            this.SetParamObj(map, prefix + "FlowGroupOptions.", this.FlowGroupOptions);
            this.SetParamSimple(map, prefix + "FlowGroupType", this.FlowGroupType);
            this.SetParamSimple(map, prefix + "FlowGroupDeadline", this.FlowGroupDeadline);
        }
    }
}


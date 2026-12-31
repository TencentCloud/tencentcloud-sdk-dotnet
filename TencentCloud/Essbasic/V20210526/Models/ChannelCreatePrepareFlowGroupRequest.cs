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

namespace TencentCloud.Essbasic.V20210526.Models
{
    using System.Collections.Generic;

    public class ChannelCreatePrepareFlowGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>合同组中每个合同签署流程的信息，合同组中最少包含2个合同，不能超过<font color="red">20</font>个合同。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaseFlowInfos")]
        public BaseFlowInfo[] BaseFlowInfos{ get; set; }

        /// <summary>
        /// <p>合同组的名称（可自定义此名称），长度不能超过200，只能由中文、字母、数字和下划线组成。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupName")]
        public string FlowGroupName{ get; set; }

        /// <summary>
        /// <p>资源类型，取值有： <ul><li> <strong>1</strong>：模板</li> <li> <strong>2</strong>：文件</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public long? ResourceType{ get; set; }

        /// <summary>
        /// <p>合同的发起企业和发起人信息，<a href="https://qcloudimg.tencent-cloud.cn/raw/b69f8aad306c40b7b78d096e39b2edbb.png" target="_blank">点击查看合同发起企业和人展示的位置</a></p><p>此接口下面信息必填。</p><ul><li>渠道应用标识: <a href="https://qcloudimg.tencent-cloud.cn/raw/a71872de3d540d55451e3e73a2ad1a6e.png" target="_blank">Agent.AppId</a></li><li>第三方平台子客企业标识: Agent.ProxyOrganizationOpenId（合同的发起企业）</li><li>第三方平台子客企业中的员工标识: Agent.ProxyOperator.OpenId （合同的发起人）</li></ul><p>合同的发起企业和发起人必需已经完成实名，并加入企业</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Agent")]
        public Agent Agent{ get; set; }

        /// <summary>
        /// <p>合同组发起参数控制，包括对合同组名称、过期时间、发起后签署以及查看等操作</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupOptions")]
        public FlowGroupOptions FlowGroupOptions{ get; set; }

        /// <summary>
        /// <p>合同组类型，会应用到所有子合同</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupType")]
        public string FlowGroupType{ get; set; }

        /// <summary>
        /// <p>合同组过期时间，会应用到所有子合同</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupDeadline")]
        public long? FlowGroupDeadline{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "BaseFlowInfos.", this.BaseFlowInfos);
            this.SetParamSimple(map, prefix + "FlowGroupName", this.FlowGroupName);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamObj(map, prefix + "Agent.", this.Agent);
            this.SetParamObj(map, prefix + "FlowGroupOptions.", this.FlowGroupOptions);
            this.SetParamSimple(map, prefix + "FlowGroupType", this.FlowGroupType);
            this.SetParamSimple(map, prefix + "FlowGroupDeadline", this.FlowGroupDeadline);
        }
    }
}


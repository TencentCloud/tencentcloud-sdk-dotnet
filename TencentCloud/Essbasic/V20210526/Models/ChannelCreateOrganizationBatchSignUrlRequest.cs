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

    public class ChannelCreateOrganizationBatchSignUrlRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>关于渠道应用的相关信息，包括子客企业及应用编、号等详细内容，您可以参阅开发者中心所提供的 Agent 结构体以获取详细定义。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Agent")]
        public Agent Agent{ get; set; }

        /// <summary>
        /// <p>请指定需执行批量签署的流程ID，数量范围为1-100。 您可登录腾讯电子签控制台，浏览 &quot;合同&quot;-&gt;&quot;合同中心&quot; 以查阅某一合同的FlowId（在页面中显示为合同ID）。 用户将利用链接对这些合同实施批量操作。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowIds")]
        public string[] FlowIds{ get; set; }

        /// <summary>
        /// <p>第三方应用平台的用户openid。 您可登录腾讯电子签控制台，在 &quot;更多能力&quot;-&gt;&quot;组织管理&quot; 中查阅某位员工的OpenId。 OpenId必须是传入合同（FlowId）中的签署人。</p><ul><li>1. 若OpenId为空，Name和Mobile 必须提供。</li><li>2. 若OpenId 与 Name，Mobile均存在，将优先采用OpenId对应的员工。    </li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenId")]
        public string OpenId{ get; set; }

        /// <summary>
        /// <p>签署方经办人的姓名。<br>经办人的姓名将用于身份认证和电子签名，请确保填写的姓名为签署方的真实姓名，而非昵称等代名。</p><p>注：<code>请确保和合同中填入的一致</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>员工手机号，必须与姓名一起使用。 如果OpenId为空，则此字段不能为空。同时，姓名和手机号码必须与传入合同（FlowId）中的签署人信息一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mobile")]
        public string Mobile{ get; set; }

        /// <summary>
        /// <p>合同组Id，传入此参数则可以不传FlowIds</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowGroupId")]
        public string FlowGroupId{ get; set; }

        /// <summary>
        /// <p>是否允许此链接中签署方批量拒签。 <ul><li>false (默认): 不允许批量拒签</li> <li>true : 允许批量拒签。</li></ul></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanBatchReject")]
        public bool? CanBatchReject{ get; set; }

        /// <summary>
        /// <p>动态签署方领取链接配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicSignOption")]
        public DynamicSignOption DynamicSignOption{ get; set; }

        /// <summary>
        /// <p>为签署方经办人在签署合同中的参与方ID，必须与参数FlowIds数组一一对应。 注：生成动态签署方领取时此参数必传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecipientIds")]
        public string[] RecipientIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Agent.", this.Agent);
            this.SetParamArraySimple(map, prefix + "FlowIds.", this.FlowIds);
            this.SetParamSimple(map, prefix + "OpenId", this.OpenId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Mobile", this.Mobile);
            this.SetParamSimple(map, prefix + "FlowGroupId", this.FlowGroupId);
            this.SetParamSimple(map, prefix + "CanBatchReject", this.CanBatchReject);
            this.SetParamObj(map, prefix + "DynamicSignOption.", this.DynamicSignOption);
            this.SetParamArraySimple(map, prefix + "RecipientIds.", this.RecipientIds);
        }
    }
}


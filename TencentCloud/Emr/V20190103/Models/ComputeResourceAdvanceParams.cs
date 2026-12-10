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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class ComputeResourceAdvanceParams : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>节点Label数组</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public TkeLabel[] Labels{ get; set; }

        /// <summary>
        /// <p>节点污点</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Taints")]
        public Taint[] Taints{ get; set; }

        /// <summary>
        /// <p>base64 编码的用户脚本，在初始化节点之前执行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreStartUserScript")]
        public string PreStartUserScript{ get; set; }

        /// <summary>
        /// <p>base64 编码的用户脚本, 此脚本会在 k8s 组件运行后执行, 需要用户保证脚本的可重入及重试逻辑, 脚本及其生成的日志文件可在节点的 /data/ccs_userscript/ 路径查看</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserScript")]
        public string UserScript{ get; set; }

        /// <summary>
        /// <p>节点组Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TkeClusterNodePool")]
        public string TkeClusterNodePool{ get; set; }

        /// <summary>
        /// <p>加入节点池的模式</p><p>枚举值：</p><ul><li>Inherit： 从节点池继承配置</li><li>OnlyJoin： 仅加入节点池，不继承配置</li></ul><p>默认值：Inherit</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodePoolJoinMode")]
        public string NodePoolJoinMode{ get; set; }

        /// <summary>
        /// <p>SSH密钥ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicKeyId")]
        public string PublicKeyId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Labels.", this.Labels);
            this.SetParamArrayObj(map, prefix + "Taints.", this.Taints);
            this.SetParamSimple(map, prefix + "PreStartUserScript", this.PreStartUserScript);
            this.SetParamSimple(map, prefix + "UserScript", this.UserScript);
            this.SetParamSimple(map, prefix + "TkeClusterNodePool", this.TkeClusterNodePool);
            this.SetParamSimple(map, prefix + "NodePoolJoinMode", this.NodePoolJoinMode);
            this.SetParamSimple(map, prefix + "PublicKeyId", this.PublicKeyId);
        }
    }
}


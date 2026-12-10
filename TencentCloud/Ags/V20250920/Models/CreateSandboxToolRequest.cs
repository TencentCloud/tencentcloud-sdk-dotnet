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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class CreateSandboxToolRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>沙箱工具名称，长度 1-50 字符，支持英文、数字、下划线和连接线。同一 AppId 下沙箱工具名称必须唯一</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolName")]
        public string ToolName{ get; set; }

        /// <summary>
        /// <p>沙箱工具类型，目前支持：browser、code-interpreter、custom等</p><p>枚举值：</p><ul><li>browser： browser</li><li>code-interpreter： code-interpreter</li><li>mobile： mobile</li><li>osworld： osworld</li><li>custom： custom</li><li>swebench： swebench</li><li>aio： aio</li><li>android-world： android-world</li><li>waa： waa</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolType")]
        public string ToolType{ get; set; }

        /// <summary>
        /// <p>网络配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkConfiguration")]
        public NetworkConfiguration NetworkConfiguration{ get; set; }

        /// <summary>
        /// <p>沙箱工具描述，最大长度 200 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>默认超时时间，支持格式：5m、300s、1h 等，不指定则使用系统默认值（5 分钟）。最大 24 小时</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultTimeout")]
        public string DefaultTimeout{ get; set; }

        /// <summary>
        /// <p>标签规格，为沙箱工具绑定标签，支持多种资源类型的标签绑定</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>幂等性 Token，长度不超过 64 字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientToken")]
        public string ClientToken{ get; set; }

        /// <summary>
        /// <p>角色ARN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleArn")]
        public string RoleArn{ get; set; }

        /// <summary>
        /// <p>沙箱工具存储配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageMounts")]
        public StorageMount[] StorageMounts{ get; set; }

        /// <summary>
        /// <p>沙箱工具自定义配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomConfiguration")]
        public CustomConfiguration CustomConfiguration{ get; set; }

        /// <summary>
        /// <p>桌面电脑环境类沙箱配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputerConfiguration")]
        public ComputerConfiguration ComputerConfiguration{ get; set; }

        /// <summary>
        /// <p>沙箱工具日志推送相关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfiguration")]
        public LogConfiguration LogConfiguration{ get; set; }

        /// <summary>
        /// <p>常驻沙箱标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Persistent")]
        public bool? Persistent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ToolName", this.ToolName);
            this.SetParamSimple(map, prefix + "ToolType", this.ToolType);
            this.SetParamObj(map, prefix + "NetworkConfiguration.", this.NetworkConfiguration);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "DefaultTimeout", this.DefaultTimeout);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ClientToken", this.ClientToken);
            this.SetParamSimple(map, prefix + "RoleArn", this.RoleArn);
            this.SetParamArrayObj(map, prefix + "StorageMounts.", this.StorageMounts);
            this.SetParamObj(map, prefix + "CustomConfiguration.", this.CustomConfiguration);
            this.SetParamObj(map, prefix + "ComputerConfiguration.", this.ComputerConfiguration);
            this.SetParamObj(map, prefix + "LogConfiguration.", this.LogConfiguration);
            this.SetParamSimple(map, prefix + "Persistent", this.Persistent);
        }
    }
}


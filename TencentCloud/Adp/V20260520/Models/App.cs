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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class App : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>辅助信息(子状态/审批/申诉/搜索资源/特殊状态等)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuxiliaryInfo")]
        public AppAuxiliaryInfo AuxiliaryInfo{ get; set; }

        /// <summary>
        /// <p>配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public AppConfig Config{ get; set; }

        /// <summary>
        /// <p>元数据</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public AppMetadata Metadata{ get; set; }

        /// <summary>
        /// <p>应用密钥信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretInfo")]
        public AppSecretInfo SecretInfo{ get; set; }

        /// <summary>
        /// <p>分享链接信息(含访问控制)</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareUrlInfo")]
        public AppShareURLInfo ShareUrlInfo{ get; set; }

        /// <summary>
        /// <p>状态</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public AppStatusInfo Status{ get; set; }

        /// <summary>
        /// <p>企业共享配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpShareConfig")]
        public CorpShareConfig CorpShareConfig{ get; set; }

        /// <summary>
        /// <p>应用引用的共享知识库列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedKbList")]
        public AppSharedKbInfo[] SharedKbList{ get; set; }

        /// <summary>
        /// <p>portal共享配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortalShareConfig")]
        public PortalShareConfig PortalShareConfig{ get; set; }

        /// <summary>
        /// <p>应用挂载云盘</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileVolumeMountList")]
        public FileVolumeMount[] FileVolumeMountList{ get; set; }

        /// <summary>
        /// <p>A2A配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("A2AConfig")]
        public A2AConfig A2AConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "AuxiliaryInfo.", this.AuxiliaryInfo);
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamObj(map, prefix + "Metadata.", this.Metadata);
            this.SetParamObj(map, prefix + "SecretInfo.", this.SecretInfo);
            this.SetParamObj(map, prefix + "ShareUrlInfo.", this.ShareUrlInfo);
            this.SetParamObj(map, prefix + "Status.", this.Status);
            this.SetParamObj(map, prefix + "CorpShareConfig.", this.CorpShareConfig);
            this.SetParamArrayObj(map, prefix + "SharedKbList.", this.SharedKbList);
            this.SetParamObj(map, prefix + "PortalShareConfig.", this.PortalShareConfig);
            this.SetParamArrayObj(map, prefix + "FileVolumeMountList.", this.FileVolumeMountList);
            this.SetParamObj(map, prefix + "A2AConfig.", this.A2AConfig);
        }
    }
}


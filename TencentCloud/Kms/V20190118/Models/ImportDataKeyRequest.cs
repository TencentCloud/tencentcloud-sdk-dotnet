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

namespace TencentCloud.Kms.V20190118.Models
{
    using System.Collections.Generic;

    public class ImportDataKeyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据密钥的名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataKeyName")]
        public string DataKeyName{ get; set; }

        /// <summary>
        /// <p>如果导入的是明文数据密钥，则是base64 转换后的明文数据密钥，  如果导入的是密文数据密钥，则是由KMS GenerateDataKey接口生成的密文数据密钥。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImportKeyMaterial")]
        public string ImportKeyMaterial{ get; set; }

        /// <summary>
        /// <p>1:密文导入(由KMS接口生成的密文数据密钥)，2:明文导入。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImportType")]
        public ulong? ImportType{ get; set; }

        /// <summary>
        /// <p>数据密钥 的描述，最大100字节</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>当导入密文数据密钥时，无需传入根密钥,如果传入会校验此KeyId是否和密文中一致。<br>当导入明文数据密钥，KeyId 不能为空，会根据指定的根密钥加密数据密钥。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// <p>KMS 独享版对应的 HSM 集群 ID。如果指定HsmClusterId，表明根密钥在此集群里，会校验KeyId是否和HsmClusterId对应。HsmClusterId可通过查询 HSM 集群列表接口获取或在控制台查看</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HsmClusterId")]
        public string HsmClusterId{ get; set; }

        /// <summary>
        /// <p>标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataKeyName", this.DataKeyName);
            this.SetParamSimple(map, prefix + "ImportKeyMaterial", this.ImportKeyMaterial);
            this.SetParamSimple(map, prefix + "ImportType", this.ImportType);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "HsmClusterId", this.HsmClusterId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}


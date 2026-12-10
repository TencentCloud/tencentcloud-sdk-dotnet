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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class CreateVaultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 保险箱名称，长度必须大于0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VaultName")]
        public string VaultName{ get; set; }

        /// <summary>
        /// 备份保留时长（秒），必须大于0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupSaveSeconds")]
        public long? BackupSaveSeconds{ get; set; }

        /// <summary>
        /// 保险箱描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VaultDescribe")]
        public string VaultDescribe{ get; set; }

        /// <summary>
        /// KMS密钥ID，长度0-36字符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// 密钥类型，可选值：cloud（云托管密钥）、custom（自定义密钥）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyType")]
        public string KeyType{ get; set; }

        /// <summary>
        /// 密钥所在地域，长度0-32字符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyRegion")]
        public string KeyRegion{ get; set; }

        /// <summary>
        /// 锁定时间，格式：YYYY-MM-DD HH:mm:ss
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockedTime")]
        public string LockedTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VaultName", this.VaultName);
            this.SetParamSimple(map, prefix + "BackupSaveSeconds", this.BackupSaveSeconds);
            this.SetParamSimple(map, prefix + "VaultDescribe", this.VaultDescribe);
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "KeyType", this.KeyType);
            this.SetParamSimple(map, prefix + "KeyRegion", this.KeyRegion);
            this.SetParamSimple(map, prefix + "LockedTime", this.LockedTime);
        }
    }
}


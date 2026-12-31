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

namespace TencentCloud.Cbs.V20170312.Models
{
    using System.Collections.Generic;

    public class ModifyDiskSecurityConfigurationsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>默认绑定定期快照策略的可用区集合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindAutoSnapshotPolicy")]
        public string[] BindAutoSnapshotPolicy{ get; set; }

        /// <summary>
        /// <p>默认执行被动销毁时快照备份的可用区集合</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupDeleteDisk")]
        public string[] BackupDeleteDisk{ get; set; }

        /// <summary>
        /// <p>开启或更换当前地域的默认加密配置。省略 DefaultEncryption 时保留现有默认加密配置。传入空对象 {} 或将 KmsKeyId 设为空字符串时，使用云产品默认密钥。修改默认加密须单独请求：同时传入 BindAutoSnapshotPolicy 或 BackupDeleteDisk（即使为空数组）会返回 InvalidParameter，两类配置均不写入。当前地域未开放此功能或主账号未命中白名单时，返回 ResourceUnavailable.NotSupported。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultEncryption")]
        public DefaultEncryptionInput DefaultEncryption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "BindAutoSnapshotPolicy.", this.BindAutoSnapshotPolicy);
            this.SetParamArraySimple(map, prefix + "BackupDeleteDisk.", this.BackupDeleteDisk);
            this.SetParamObj(map, prefix + "DefaultEncryption.", this.DefaultEncryption);
        }
    }
}


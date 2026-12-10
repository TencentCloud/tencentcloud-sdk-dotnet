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

    public class BackupVolumeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 备份使用量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupVolume")]
        public float? BackupVolume{ get; set; }

        /// <summary>
        /// 备份类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupType")]
        public string BackupType{ get; set; }

        /// <summary>
        /// 备份方式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupMethod")]
        public string BackupMethod{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BackupVolume", this.BackupVolume);
            this.SetParamSimple(map, prefix + "BackupType", this.BackupType);
            this.SetParamSimple(map, prefix + "BackupMethod", this.BackupMethod);
        }
    }
}


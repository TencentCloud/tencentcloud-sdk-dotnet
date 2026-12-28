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

namespace TencentCloud.Bdrc.V20260330.Models
{
    using System.Collections.Generic;

    public class ModifyFileBackupAttributeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 备份ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupId")]
        public string BackupId{ get; set; }

        /// <summary>
        /// <p>备份的名称，最长128个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupName")]
        public string BackupName{ get; set; }

        /// <summary>
        /// 是否为永久保留的备份。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPermanent")]
        public bool? IsPermanent{ get; set; }

        /// <summary>
        /// 备份到期时间，ISO 8601 格式字符串，如 2026-01-01T00:00:00+08:00。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deadline")]
        public string Deadline{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BackupId", this.BackupId);
            this.SetParamSimple(map, prefix + "BackupName", this.BackupName);
            this.SetParamSimple(map, prefix + "IsPermanent", this.IsPermanent);
            this.SetParamSimple(map, prefix + "Deadline", this.Deadline);
        }
    }
}


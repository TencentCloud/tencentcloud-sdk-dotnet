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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class ModifyBackupEncryptionStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID，格式如：cdb-XXXX。与云数据库控制台页面中显示的实例 ID 相同。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 设置实例新增的自动物理备份文件默认加密状态。可选值为 on或者off。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionStatus")]
        public string EncryptionStatus{ get; set; }

        /// <summary>
        /// 设置实例新增的自动日志备份文件默认加密状态。可选值为 on或者off。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BinlogEncryptionStatus")]
        public string BinlogEncryptionStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "EncryptionStatus", this.EncryptionStatus);
            this.SetParamSimple(map, prefix + "BinlogEncryptionStatus", this.BinlogEncryptionStatus);
        }
    }
}


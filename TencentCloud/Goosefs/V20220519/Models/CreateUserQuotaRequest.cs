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

namespace TencentCloud.Goosefs.V20220519.Models
{
    using System.Collections.Generic;

    public class CreateUserQuotaRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文件系统id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// 配额类型，UID或GID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaType")]
        public string QuotaType{ get; set; }

        /// <summary>
        /// 配额对象名称，对应UID或者GID的值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaObjectName")]
        public string QuotaObjectName{ get; set; }

        /// <summary>
        /// 容量配额（需带单位G）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaSizeLimit")]
        public string QuotaSizeLimit{ get; set; }

        /// <summary>
        /// 文件数配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaFilesLimit")]
        public string QuotaFilesLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "QuotaType", this.QuotaType);
            this.SetParamSimple(map, prefix + "QuotaObjectName", this.QuotaObjectName);
            this.SetParamSimple(map, prefix + "QuotaSizeLimit", this.QuotaSizeLimit);
            this.SetParamSimple(map, prefix + "QuotaFilesLimit", this.QuotaFilesLimit);
        }
    }
}


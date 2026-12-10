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

namespace TencentCloud.Bma.V20210624.Models
{
    using System.Collections.Generic;

    public class File : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文件下载地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileUrl")]
        public string FileUrl{ get; set; }

        /// <summary>
        /// 文件类型 1-委托书 2-授权书 5-存证证书 11-营业执照
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public long? FileType{ get; set; }

        /// <summary>
        /// 文件有效开始日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidStartDate")]
        public string ValidStartDate{ get; set; }

        /// <summary>
        /// 文件有效截止日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidEndDate")]
        public string ValidEndDate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileUrl", this.FileUrl);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "ValidStartDate", this.ValidStartDate);
            this.SetParamSimple(map, prefix + "ValidEndDate", this.ValidEndDate);
        }
    }
}


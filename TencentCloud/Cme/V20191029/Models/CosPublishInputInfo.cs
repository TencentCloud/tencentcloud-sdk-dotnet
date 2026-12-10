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

namespace TencentCloud.Cme.V20191029.Models
{
    using System.Collections.Generic;

    public class CosPublishInputInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 发布生成的对象存储文件所在的 COS Bucket 名，如 TopRankVideo-125xxx88。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bucket")]
        public string Bucket{ get; set; }

        /// <summary>
        /// 发布生成的对象存储文件所在的 COS Bucket 所属园区，如 ap-chongqing。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 发布生成的视频在 COS 存储的对象键。对象键（ObjectKey）是对象（Object）在存储桶（Bucket）中的唯一标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoKey")]
        public string VideoKey{ get; set; }

        /// <summary>
        /// 发布生成的封面在 COS 存储的对象键。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverKey")]
        public string CoverKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Bucket", this.Bucket);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "VideoKey", this.VideoKey);
            this.SetParamSimple(map, prefix + "CoverKey", this.CoverKey);
        }
    }
}


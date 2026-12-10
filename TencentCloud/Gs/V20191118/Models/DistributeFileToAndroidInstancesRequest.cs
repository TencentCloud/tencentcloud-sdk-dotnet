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

namespace TencentCloud.Gs.V20191118.Models
{
    using System.Collections.Generic;

    public class DistributeFileToAndroidInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 安卓实例 ID 列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AndroidInstanceIds")]
        public string[] AndroidInstanceIds{ get; set; }

        /// <summary>
        /// 文件下载 URL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileURL")]
        public string FileURL{ get; set; }

        /// <summary>
        /// 上传目标目录，只能上传到 /sdcard/ 目录或其子目录下
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationDirectory")]
        public string DestinationDirectory{ get; set; }

        /// <summary>
        /// 目标文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationFileName")]
        public string DestinationFileName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "AndroidInstanceIds.", this.AndroidInstanceIds);
            this.SetParamSimple(map, prefix + "FileURL", this.FileURL);
            this.SetParamSimple(map, prefix + "DestinationDirectory", this.DestinationDirectory);
            this.SetParamSimple(map, prefix + "DestinationFileName", this.DestinationFileName);
        }
    }
}


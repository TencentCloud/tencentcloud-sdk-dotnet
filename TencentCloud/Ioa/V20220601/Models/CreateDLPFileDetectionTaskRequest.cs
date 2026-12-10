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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class CreateDLPFileDetectionTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文件下载链接，要求公网可访问，GET方式访问后为文件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// 文件名，带后缀
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        ///  文件md5，传入相同md5会直接使用之前缓存的结果。
        /// 
        /// > 请注意：不同文件使用相同md5送检，会命中缓存得到旧的检测结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileMd5")]
        public string FileMd5{ get; set; }

        /// <summary>
        /// 管理域实例ID，用于CAM管理域权限分配
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainInstanceId")]
        public string DomainInstanceId{ get; set; }

        /// <summary>
        /// 回调地址，暂时未使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallBackUrl")]
        public string CallBackUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FileMd5", this.FileMd5);
            this.SetParamSimple(map, prefix + "DomainInstanceId", this.DomainInstanceId);
            this.SetParamSimple(map, prefix + "CallBackUrl", this.CallBackUrl);
        }
    }
}


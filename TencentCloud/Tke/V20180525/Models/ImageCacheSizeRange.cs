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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class ImageCacheSizeRange : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>动态扩容镜像缓存盘下限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Min")]
        public ulong? Min{ get; set; }

        /// <summary>
        /// <p>动态扩容镜像缓存盘最大值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public ulong? Max{ get; set; }

        /// <summary>
        /// <p>动态扩容镜像缓存盘每次扩容大小</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Step")]
        public ulong? Step{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Min", this.Min);
            this.SetParamSimple(map, prefix + "Max", this.Max);
            this.SetParamSimple(map, prefix + "Step", this.Step);
        }
    }
}


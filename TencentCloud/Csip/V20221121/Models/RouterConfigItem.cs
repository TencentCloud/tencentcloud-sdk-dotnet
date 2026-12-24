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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class RouterConfigItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// CKafka 接入方式
        /// 枚举值：
        /// 1：公网域名接入
        /// 2：支撑环境接入
        /// 4：VPC 内部路由接入
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessMethod")]
        public long? AccessMethod{ get; set; }

        /// <summary>
        /// 该接入方式对应的 CKafka 接入地址列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VipList")]
        public VipConfigItem[] VipList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccessMethod", this.AccessMethod);
            this.SetParamArrayObj(map, prefix + "VipList.", this.VipList);
        }
    }
}


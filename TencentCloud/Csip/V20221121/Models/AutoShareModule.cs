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

    public class AutoShareModule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 计费模块
        /// 枚举值：
        /// AKSK：云API异常监测
        /// DNS：DNS威胁监测
        /// SDL：日志分析
        /// DSPM：数据安全态势管理
        /// CSPM：云安全态势管理
        /// CWP：主机安全
        /// IMAGE_SCAN：容器镜像扫描
        /// CONTAINER：容器安全
        /// NET_SCAN：网络漏洞扫描
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// 该模块是否已在保存的配置中开启。true 表示已开启自动共享，false 表示未开启。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
        }
    }
}


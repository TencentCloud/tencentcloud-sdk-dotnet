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

namespace TencentCloud.Dcdb.V20180411.Models
{
    using System.Collections.Generic;

    public class UpgradeDedicatedDCDBInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>升级类型，取值为ADD，SPLIT和EXPAND。ADD-添加分片；SPLIT-切分某个分片；EXPAND-垂直扩容某个分片</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeType")]
        public string UpgradeType{ get; set; }

        /// <summary>
        /// <p>实例ID，形如 dcdbt-mlfjm74h</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>当UpgradeType取值为ADD时，添加分片的配置参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddShardConfig")]
        public AddShardConfig AddShardConfig{ get; set; }

        /// <summary>
        /// <p>当UpgradeType取值为EXPAND时，垂直扩容分片的配置参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpandShardConfig")]
        public ExpandShardConfig ExpandShardConfig{ get; set; }

        /// <summary>
        /// <p>当UpgradeType取值为SPLIT时，切分分片的配置参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SplitShardConfig")]
        public SplitShardConfig SplitShardConfig{ get; set; }

        /// <summary>
        /// <p>错过切换时间窗口时，是否自动重试一次，0-否，1-是</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchAutoRetry")]
        public long? SwitchAutoRetry{ get; set; }

        /// <summary>
        /// <p>切换时间窗口开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchStartTime")]
        public string SwitchStartTime{ get; set; }

        /// <summary>
        /// <p>切换时间窗口结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchEndTime")]
        public string SwitchEndTime{ get; set; }

        /// <summary>
        /// <p>多个分片同时发起扩容，并发切换中的切换时间间隔，即当前分片切换开始时间和下一个分片的切换开始时间间隔，不传默认为1。</p><p>取值范围：[1, 180]</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchInterval")]
        public long? SwitchInterval{ get; set; }

        /// <summary>
        /// <p>主节点所在机器，类似svr-xxx</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterHostId")]
        public string MasterHostId{ get; set; }

        /// <summary>
        /// <p>备节点所在机器，类似[svr-xxx1,svr-xxx2]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SlaveHostIds")]
        public string[] SlaveHostIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UpgradeType", this.UpgradeType);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamObj(map, prefix + "AddShardConfig.", this.AddShardConfig);
            this.SetParamObj(map, prefix + "ExpandShardConfig.", this.ExpandShardConfig);
            this.SetParamObj(map, prefix + "SplitShardConfig.", this.SplitShardConfig);
            this.SetParamSimple(map, prefix + "SwitchAutoRetry", this.SwitchAutoRetry);
            this.SetParamSimple(map, prefix + "SwitchStartTime", this.SwitchStartTime);
            this.SetParamSimple(map, prefix + "SwitchEndTime", this.SwitchEndTime);
            this.SetParamSimple(map, prefix + "SwitchInterval", this.SwitchInterval);
            this.SetParamSimple(map, prefix + "MasterHostId", this.MasterHostId);
            this.SetParamArraySimple(map, prefix + "SlaveHostIds.", this.SlaveHostIds);
        }
    }
}

